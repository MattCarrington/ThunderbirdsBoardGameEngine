import re
import xml.etree.ElementTree as ET
from pathlib import Path


def main():
    root = Path(__file__).resolve().parents[2]
    packages = ET.parse(root / "Directory.Packages.props")
    dockerfile = (
        root / "tests/SmokeTests/ThunderbirdsBoardGameEngine.SmokeTests/Dockerfile"
    ).read_text(encoding="utf-8")
    images = re.findall(
        r"^\s*FROM[ \t]+mcr\.microsoft\.com/playwright/dotnet:v"
        r"(\d+\.\d+\.\d+)-[\w.-]+(?:@\S+)?(?=[ \t\r\n]|$)",
        dockerfile,
        re.MULTILINE | re.IGNORECASE,
    )
    versions = {}
    for name in ("Microsoft.Playwright", "Microsoft.Playwright.Xunit.v3"):
        entries = packages.findall(f".//PackageVersion[@Include='{name}']")
        versions[name] = entries[0].get("Version") if len(entries) == 1 else None
    versions["Smoke-test Docker base image"] = images[0] if len(images) == 1 else None

    for name, version in versions.items():
        print(f"{name}: {version or 'missing or ambiguous'}", flush=True)

    if not all(versions.values()) or len(set(versions.values())) != 1:
        raise SystemExit(
            "Set both Playwright NuGet packages and the smoke-test Docker base "
            "image to the same Playwright version."
        )


if __name__ == "__main__":
    main()
