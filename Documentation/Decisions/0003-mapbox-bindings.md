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
