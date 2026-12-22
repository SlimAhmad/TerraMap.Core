# Risk register

Opened in phase 0 on 22 December 2026. Review it at the start of each phase.

| # | Risk | Likelihood | Impact | What we do about it | Checked in phase |
| --- | --- | --- | --- | --- | --- |
| 1 | GPL code from GMap.NET reaches TerraMap | Low | High | [KeepOrReplace.md](KeepOrReplace.md) bans `Internals/Threading`. Every `IMPORT` pull request lists its source files and their headers | 1, 2 |
| 2 | A MapLibre Native FFI release breaks the API or ABI | High | Medium | Pin one exact version, keep it behind `IMapRenderer`, upgrade in its own pull request | 3 |
| 3 | FFI isn't tested on real Android arm64 and iOS devices | Medium | High | Test on physical devices in phase 3 before choosing it for mobile. Native SDK bindings are the fallback | 3 |
| 4 | Avalonia can't draw controls over a native map view | High | Medium | Prefer drawing the map into a texture. See [decision 4](../Decisions/0004-renderer-surface-hosting.md) | 2, 3, 5 |
| 5 | tile.openstreetmap.org blocks TerraMap users | Medium | High | Apps set their own User-Agent, attribution is always shown, cache headers are honoured (7 days if unknown), and offline download is refused for that source | 2, 6 |
| 6 | Mapbox terms: mobile must use Mobile SDKs, and results can't be cached | Medium | High | Mobile hosts can't register the HTTP provider. No route, matrix or search caching | 4, 6 |
| 7 | Android Matrix has no clearly approved access path | High | Low | Off until Mapbox answers in writing | 4 |
| 8 | Mapbox Navigation iOS SDK is Swift only | High | High | Small `@objc` wrapper, grown feature by feature | 4 |
| 9 | Mapbox SDK releases break our bindings | High | Medium | One pinned Maps, Navigation and Search set, and a scripted update | 4 |
| 10 | Redistributing Mapbox binaries in NuGet packages may breach their terms | Medium | High | Download the SDKs at build time with the app's own token | 4, 7 |
| 11 | .NET 11 leaves support around November 2028 | High | Low | Move to .NET 12 LTS after it ships | 7 |
| 12 | The service hierarchy erodes as features are added | Medium | High | `ServiceDependencyTests` fails the build on any breach | All |
| 13 | A dependency ships with a known vulnerability | Medium | Medium | Keep NuGet audit warnings on and fix them when they appear | All |
| 14 | A secret token is committed | Low | High | Tokens come from environment variables or GitHub secrets only | 4 |

## Open questions for Mapbox

1. May Directions, Geocoding and Search results be shown on a map that isn't a Mapbox map?
2. Does the Mapbox Java SDK count as a Mobile SDK for Matrix calls inside Android apps?
3. Is direct Directions API use for desktop and web navigation billed and licensed as we expect, including the vehicle-usage licence?
