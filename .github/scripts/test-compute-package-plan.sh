#!/usr/bin/env bash

set -euo pipefail

SCRIPT_DIRECTORY=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)
PLANNER="$SCRIPT_DIRECTORY/compute-package-plan.py"
PYTHON_COMMAND="${PYTHON_COMMAND:-python3}"
TEST_ROOT=$(mktemp -d)
trap 'rm -rf "$TEST_ROOT"' EXIT

PASSED=0

run_test() {
  local name="$1"
  local changed_files="$2"
  local expected="$3"
  local package_props_diff="${4:-}"
  local changed_file="$TEST_ROOT/changed-$PASSED.txt"
  local package_diff_file="$TEST_ROOT/package-diff-$PASSED.txt"
  local output_file="$TEST_ROOT/output-$PASSED.txt"

  printf '%s\n' "$changed_files" > "$changed_file"
  printf '%s\n' "$package_props_diff" > "$package_diff_file"

  CHANGED_FILES_PATH="$changed_file" \
    PACKAGE_PROPS_DIFF_PATH="$package_diff_file" \
    GITHUB_OUTPUT="$output_file" \
    "$PYTHON_COMMAND" "$PLANNER" >/dev/null

  actual=$(sed -n 's/^plan=//p' "$output_file" | "$PYTHON_COMMAND" -c \
    'import json, sys; print(json.dumps([item["package_id"] for item in json.load(sys.stdin)], separators=(",", ":")))')

  if [ "$actual" != "$expected" ]; then
    echo "FAIL: $name: expected $expected, got $actual" >&2
    exit 1
  fi

  PASSED=$((PASSED + 1))
  echo "PASS: $name"
}

run_test \
  "Rules.Contracts selects its consumers" \
  "src/Rules/ThunderbirdsBoardGameEngine.Rules.Contracts/Dtos/Response.cs" \
  '["ThunderbirdsBoardGameEngine.Rules.Contracts","ThunderbirdsBoardGameEngine.Rules.Client","ThunderbirdsBoardGameEngine.Rules.WireMock"]'

run_test \
  "Rules.Client selects only itself" \
  "src/Rules/ThunderbirdsBoardGameEngine.Rules.Client/MovementClient.cs" \
  '["ThunderbirdsBoardGameEngine.Rules.Client"]'

run_test \
  "Rules.WireMock selects only itself" \
  "tools/Rules/ThunderbirdsBoardGameEngine.Rules.WireMock/MovementStub.cs" \
  '["ThunderbirdsBoardGameEngine.Rules.WireMock"]'

run_test \
  "GameState.Contracts selects its consumers" \
  "src/GameState/ThunderbirdsBoardGameEngine.GameState.Contracts/Dtos/Response.cs" \
  '["ThunderbirdsBoardGameEngine.GameState.Contracts","ThunderbirdsBoardGameEngine.GameState.Client","ThunderbirdsBoardGameEngine.GameState.WireMock"]'

run_test \
  "GameState.Client selects only itself" \
  "src/GameState/ThunderbirdsBoardGameEngine.GameState.Client/GameStateClient.cs" \
  '["ThunderbirdsBoardGameEngine.GameState.Client"]'

run_test \
  "GameState.WireMock selects only itself" \
  "tools/GameState/ThunderbirdsBoardGameEngine.GameState.WireMock/GameStateStub.cs" \
  '["ThunderbirdsBoardGameEngine.GameState.WireMock"]'

run_test \
  "Client.Core selects both clients" \
  "src/Common/ThunderbirdsBoardGameEngine.Client.Core/ApiResult.cs" \
  '["ThunderbirdsBoardGameEngine.Client.Core","ThunderbirdsBoardGameEngine.Rules.Client","ThunderbirdsBoardGameEngine.GameState.Client"]'

run_test \
  "WireMock.Hosting selects both WireMock packages" \
  "tools/Common/ThunderbirdsBoardGameEngine.WireMock.Hosting/Server.cs" \
  '["ThunderbirdsBoardGameEngine.WireMock.Hosting","ThunderbirdsBoardGameEngine.Rules.WireMock","ThunderbirdsBoardGameEngine.GameState.WireMock"]'

run_test \
  "Shared HTTP dependency selects both clients" \
  "Directory.Packages.props" \
  '["ThunderbirdsBoardGameEngine.Rules.Client","ThunderbirdsBoardGameEngine.GameState.Client"]' \
  '+    <PackageVersion Include="Microsoft.Extensions.Http" Version="8.0.2" />'

run_test \
  "Client.Core dependency propagates to both clients" \
  "Directory.Packages.props" \
  '["ThunderbirdsBoardGameEngine.Client.Core","ThunderbirdsBoardGameEngine.Rules.Client","ThunderbirdsBoardGameEngine.GameState.Client"]' \
  '+    <PackageVersion Include="Microsoft.Extensions.DependencyInjection" Version="8.0.2" />'

run_test \
  "WireMock.Hosting dependency propagates to both WireMock packages" \
  "Directory.Packages.props" \
  '["ThunderbirdsBoardGameEngine.WireMock.Hosting","ThunderbirdsBoardGameEngine.Rules.WireMock","ThunderbirdsBoardGameEngine.GameState.WireMock"]' \
  '+    <PackageVersion Include="WireMock.Net" Version="1.20.0" />'

run_test \
  "Test-only dependency selects no packages" \
  "Directory.Packages.props" \
  '[]' \
  '+    <PackageVersion Include="xunit.v3" Version="3.3.0" />'

run_test \
  "Unrelated changes select no packages" \
  "docs/package-lifecycle.md" \
  '[]'

echo "All $PASSED compute-package-plan tests passed."

# Exercise the PR check with a central dependency bump and no client source changes.
(
  cd "$TEST_ROOT"
  git init -q
  git config user.name "Package planner test"
  git config user.email "package-test@example.invalid"
  git config commit.gpgsign false

  projects=(
    src/Common/ThunderbirdsBoardGameEngine.Client.Core/ThunderbirdsBoardGameEngine.Client.Core.csproj
    src/Rules/ThunderbirdsBoardGameEngine.Rules.Client/ThunderbirdsBoardGameEngine.Rules.Client.csproj
    src/GameState/ThunderbirdsBoardGameEngine.GameState.Client/ThunderbirdsBoardGameEngine.GameState.Client.csproj
  )

  write_version() {
    printf '<Project><PropertyGroup><Version>%s</Version></PropertyGroup></Project>\n' "$2" > "$1"
  }

  for project in "${projects[@]}"; do
    mkdir -p "$(dirname "$project")"
    write_version "$project" 0.1.9
  done
  printf '<PackageVersion Include="Microsoft.Extensions.DependencyInjection" Version="10.0.13" />\n' > Directory.Packages.props
  git add -- Directory.Packages.props "${projects[@]}"
  git commit -qm base
  base=$(git rev-parse HEAD)

  printf '<PackageVersion Include="Microsoft.Extensions.DependencyInjection" Version="10.0.14" />\n' > Directory.Packages.props
  write_version "${projects[0]}" 0.1.10
  write_version "${projects[1]}" 0.2.0
  git commit -qam 'Bump dependency and two packages'

  if output=$("$PYTHON_COMMAND" "$PLANNER" --check-base "$base" 2>&1); then
    echo "FAIL: PR check accepted an unchanged downstream package version" >&2
    exit 1
  fi
  if [[ "$output" != *"${projects[2]}: bump <Version> above 0.1.9 (found 0.1.9)."* ]]; then
    echo "FAIL: PR check did not identify the missing downstream version bump: $output" >&2
    exit 1
  fi

  "$PYTHON_COMMAND" "$PLANNER" --bump-patches-from "$base" >/dev/null
  if [[ "$(git diff --name-only)" != "${projects[2]}" ]]; then
    echo "FAIL: patch mode should only edit the package with an unchanged version" >&2
    exit 1
  fi
  if ! grep -Fq '<Version>0.1.10</Version>' "${projects[2]}"; then
    echo "FAIL: patch mode did not increment the patch exactly once" >&2
    exit 1
  fi

  git commit -qam 'Bump remaining consumer'
  "$PYTHON_COMMAND" "$PLANNER" --check-base "$base" >/dev/null
  "$PYTHON_COMMAND" "$PLANNER" --bump-patches-from "$base" >/dev/null
  git diff --exit-code
  echo "PASS: patch mode bumps the downstream package once and preserves existing bumps"
)
