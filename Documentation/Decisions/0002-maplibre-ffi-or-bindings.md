# Decision 2: Try MapLibre Native FFI first

- Status: accepted on 22 December 2026, when pull request 1 was merged
- Date: 22 December 2026

## Context

There are two ways to draw MapLibre vector maps from .NET: the official FFI package, or our own bindings to the Android and iOS SDKs. Only the FFI covers Windows and Linux. It's still before version 1, and its .NET builds for real Android and iOS devices are built but not tested in its CI.

## Decision

- Desktop: use `Maplibre.NativeFfi`, pinned to one exact version.
- Android and iOS: try the FFI first, on physical devices, in phase 3. If it fails there, bind the native MapLibre SDKs in `TerraMap.Bindings.MapLibre.*`.
- Blazor: use MapLibre GL JS.
- No FFI type appears outside `TerraMap.Rendering.MapLibre`.

## Consequences

- One renderer could cover five platforms.
- The two mobile binding packages in the plan are only built if the FFI fails on mobile.
- FFI upgrades will need code changes until it reaches version 1.
