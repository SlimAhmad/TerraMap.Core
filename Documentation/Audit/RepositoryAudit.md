# Repository audit

Audit date: 22 December 2026. Every finding below comes from the commit listed for that repository.

## Commits

| Repository | Commit | Commit date | Licence in the repository |
| --- | --- | --- | --- |
| [judero01col/GMap.NET](https://github.com/judero01col/GMap.NET) | `392d163f482159232020b8338835d4889fc73f16` | 2026-12-21 | MIT, with a terms-of-service warning. Some files carry other licences, see below |
| [maplibre/maplibre-native](https://github.com/maplibre/maplibre-native) | `3541dcac6e031d277d4e0deda83be46946873d4c` | 2026-12-17 | BSD-2-Clause |
| [maplibre/maplibre-native-ffi](https://github.com/maplibre/maplibre-native-ffi) | `c2a96fa02366cd53e8bc18c0d22df1780b252c76` | 2026-12-19 | BSD-2-Clause |
| [tuyen-vuduc/mapbox-maui](https://github.com/tuyen-vuduc/mapbox-maui) | `0e56b70d083ec82a6c38e01a64f36803aa799596` | 2025-10-14 | BSD-3-Clause |
| [matthewrdev/mapbox-for-dotnet](https://github.com/matthewrdev/mapbox-for-dotnet) | `c1ceb22e4bfd4b3cc1dda4cffa32e8b433e4b60f` | 2026-12-20 | BSD-3-Clause, in `android/LICENSE`, `ios/LICENSE` and `ios/bridge/LICENSE`. There is no licence file at the root |
| [The-Standard-Organization/EventHighway](https://github.com/The-Standard-Organization/EventHighway) | `e7af2dc968a57f87e974ad89a018068a6e72a61b` | 2026-07-18 | Structure reference only |

GMap.NET and mapbox-for-dotnet were read in depth. MapLibre Native was only checked for its platform folders and licence. No native SDK, Android or iOS project was built for this audit. That happens in phases 3 and 4.

## GMap.NET

### Inventory

| Area | Contents |
| --- | --- |
| `GMap.NET.Core` | 177 C# files, about 34,000 lines. Targets net46 to net10.0. Depends on Newtonsoft.Json, System.Data.SQLite, SourceGear.sqlite3 and System.Data.SqlClient |
| UI packages | WinForms, WPF, Avalonia and Blazor controls |
| Tests | 55 MSTest tests. 31 run offline, and the rest call live services |

The Avalonia package can't be used as a starting point. It pins Avalonia 0.10.22, and from .NET 6 up it only targets `-windows` frameworks. TerraMap needs Avalonia 12 on Windows and Linux.

### Build and test on Linux

Run on .NET SDK 11.0.101 with the test project narrowed to `net10.0` and rolled forward to the .NET 11 runtime:

```bash
cd UnitTest/UnitTest.GMap.NET.Core
DOTNET_ROLL_FORWARD=Major dotnet test -f net10.0 --filter "FullyQualifiedName~OfflineCoreTests"
```

It builds. 29 of the 31 offline tests pass and 2 fail. Both fail for the same reason: creating `GMaps.Instance` throws, because its memory cache uses a lock that calls Windows' `kernel32.dll`. So the central class of GMap.NET doesn't start on Linux.

### Findings that affect reuse

1. **A GPL file sits inside the MIT package.** `Internals/Threading/FastResourceLock.cs` has a GPL-3.0-or-later header (Process Hacker). `FastReaderWriterLock`, `MemoryCache`, `TileMatrix` and `Core` all use it. TerraMap must not copy it, or ship GMap.NET.Core as a dependency.
2. **Other third-party code.** `Internals/SocksProxySocket` carries a BSD-style KPD-Team licence. `Internals/Compression/ZipStorer.cs` names its author but has no licence text.
3. **Global state.** `GMaps.Instance`, `Cache.Instance` and every provider's `Instance` are static singletons. TerraMap needs several independent maps in one app.
4. **Providers mix concerns.** One provider class builds URLs, sends HTTP, caches, parses and reports errors.
5. **Almost no cancellation.** Tile and service calls are synchronous at their core and take no cancellation token.
6. **Projection maths is sound but needs work.**
   - `MercatorProjection` rounds pixels to whole numbers, so smooth zoom and rotation lose precision.
   - The tile count uses `1 << zoom` on a 32-bit integer, which overflows at zoom 31.
   - `GetAreaTileList` doesn't stop at the last tile and doesn't handle the antimeridian.
   - `PureProjection` holds optional lookup caches that never shrink and aren't thread-safe.
7. **Polylines.** The codec is fixed at precision 5. OSRM's `polyline6` and Valhalla use precision 6. Truncated input is accepted silently.
8. **Memory cache.** It evicts the oldest tile added, not the least recently used one.
9. **Latitude sign.** `PointLatLng.Offset` and `+` subtract latitude, which is easy to misuse. TerraMap won't keep those operators.

What to do with each part is in [KeepOrReplace.md](KeepOrReplace.md).

## MapLibre Native FFI

- NuGet packages `Maplibre.NativeFfi` and `Maplibre.NativeFfi.Runtime`, latest 0.202612.5, targeting net10.0. The runtime package pins the exact matching binding version.
- The project warns that until version 1 "any release can break the API, the ABI, or documented behavior".
- At this commit it builds its engine from [maplibre/mln-rs](https://github.com/maplibre/mln-rs) at `908d4dc21b18129f1f8fa697abb65dea01268b19`, not from the maplibre-native commit above. Its licence still has to be checked before phase 3.
- It renders to a window surface or into textures that the host app draws, and it has a WPF example. We found no Avalonia or MAUI example.

.NET support published at [maplibre.org/maplibre-native-ffi](https://maplibre.org/maplibre-native-ffi/) on the audit date:

| Platform | Tested in CI | Built only |
| --- | --- | --- |
| Windows x64, arm64 | Vulkan, OpenGL | D3D12 |
| Linux x64, arm64 | Vulkan, OpenGL | |
| macOS arm64 | Metal, Vulkan, OpenGL | |
| macOS x64 | Metal | Vulkan, OpenGL |
| Android x64 | Vulkan, OpenGL | |
| Android arm64, arm (real phones) | | Vulkan, OpenGL |
| iOS simulator, Mac Catalyst | Metal | |
| iOS device | | Metal |

The browser isn't covered from .NET, so Blazor uses MapLibre GL JS.

## Mapbox bindings

| | mapbox-maui | mapbox-for-dotnet |
| --- | --- | --- |
| Targets | net8.0, Android, iOS | net11.0-android, net11.0-ios |
| Covers | Maps SDK, through a MAUI handler. 18 of 66 examples ported | Maps SDK 11.35.2, plus Common, CoreMaps and Turf on iOS |
| Navigation, Search | No | No |
| Useful to learn from | Handler and setup pattern | Gradle restore, `Transforms`, Objective-C bridge patching, harness apps, one version on both platforms |

mapbox-for-dotnet needs JDK 21, Android SDK platform 37, Xcode 27.2 and a secret Mapbox download token. TerraMap's own bindings will need a similar setup.
