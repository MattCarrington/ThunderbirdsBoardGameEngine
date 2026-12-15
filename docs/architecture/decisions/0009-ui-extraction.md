# ADR 0009: Deploy the UI independently of the API

- Status: Proposed
- Date: 2026-12-15

## Context

The Blazor WebAssembly UI and API live in the same repository. The API container includes and serves the published UI, so both ship as one artifact. The cutover baseline is UI v1.0.0, built from `8fffd7d98a007bfe6b5e858276c8ab3d12d95000` and published in the bundled `0.29.0` release.

```text
ghcr.io/mattcarrington/thunderbirds-app@sha256:ffe97c23395bf0dc36a7ec527a4797f146c5a21871f56431ffc88c3aa1f6f0ed
```

This project is a way to develop SDET skills. Independent delivery gives us a concrete problem to practise: establishing whether either application can release or roll back while the other stays on its deployed version.

## Decision

Move the existing WebAssembly UI and its tests into a dedicated repository. Give the UI its own versioned artifact and release pipeline. The UI will consume published, pinned API client packages. The API will continue to own persisted game state and game rules.

First, run the UI on its own host against the existing API. Verify the standalone UI against an API-only candidate before removing the bundled UI from the deployed API. Move SPA fallback to the UI host and remove the UI build and static assets from the API image. Both applications will continue using the embedded reference data snapshot. Blob delivery is a separate decision.

Choose public routing during the standalone-hosting story. A shared public origin can route to independently deployed applications. Separate origins require API CORS configuration and browser verification. The cutover must preserve existing game URLs.

## Consequences

Each application can publish, deploy, and roll back its own artifact. Each delivery pipeline needs evidence that its candidate works with the currently deployed version of the other application. That adds responsibility for cross-repository package updates, compatibility checks, and release diagnostics.

## Verification

- Test the candidate UI against the deployed API version and the candidate API against the deployed UI version. Record the exact artifacts used.
- Create a game with the baseline release, persist a known state, and record its GUID. After each deployment or rollback, enter that GUID in the UI and verify that the dashboard shows the persisted state. If the API rejects the baseline game's GUID, the check fails.
- Verify that an existing game URL still opens the game and that a reference-data screen loads using the embedded snapshot.
- Rehearse rolling back each application while the other stays on its newer release, and rerun those checks. Verify that the API image contains no bundled Blazor assets.
