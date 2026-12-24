# Decision 3: Build our own Mapbox bindings

- Status: accepted on 22 December 2026, when pull request 1 was merged
- Date: 22 December 2026

## Context

Existing .NET bindings cover the Maps SDK only. None covers Navigation, Search, Matrix or Map Matching. Ahmad decided on 22 December 2026 that TerraMap builds its own bindings and depends on none of the existing ones.

## Decision

- `TerraMap.Bindings.Mapbox.Android` follows the Gradle-driven approach with transforms.
- `TerraMap.Bindings.Mapbox.iOS` uses a small `@objc` Swift wrapper.
- Both bind matching Maps, Navigation and Search versions, and CI fails if they differ.
- Adapted files keep their original BSD-3 notice. `THIRD-PARTY-NOTICES` and the README credit Tuyen Vu Duc and Matthew Robbins.
- Mapbox SDKs are downloaded at build time with the app's own secret token. We don't pack them in our NuGet packages unless Mapbox confirms that's allowed.

## Consequences

- We track every Mapbox SDK release ourselves.
- iOS work needs a Mac with a current Xcode, and CI needs macOS runners from phase 4.

## Amended on 22 December 2026, while building phase 4

- Mapbox's Android downloads no longer need a secret token, so builds don't ask for one.
- One package binds all three SDKs, because they share native libraries. Its Gradle script fails the build if the versions don't belong together.
- Navigation's `internal` packages and Mapbox's older HTTP clients aren't bound.
- Mapbox GL JS isn't included in `TerraMap.Blazor`, because its licence doesn't allow that. Browsers download it from Mapbox.
- Mapbox's iOS downloads need no token either. The iOS package holds our Swift code, and the app's build compiles it with the SDKs that Xcode downloads.
- The Swift wrapper covers what TerraMap needs, not Mapbox's whole API. Sources and layers cross it as Mapbox style JSON.
- Xcode refuses Mapbox versions that don't belong together, so iOS needs no check of its own.
- The renderer has a shared part, `TerraMap.Rendering.Mapbox`, and one package for each platform that implements its broker. The shared part builds and runs its tests without the mobile SDKs.
