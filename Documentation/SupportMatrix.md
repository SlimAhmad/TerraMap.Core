# What works where

Tested means that the tests or the sample ran there. On Linux, that includes all tests. On Windows and Android, the samples ran, and on Android only on an emulator.

## Platforms

| | Linux | Windows | macOS | Android | iOS |
| --- | --- | --- | --- | --- | --- |
| Engine and providers | Tested | Not tried | Not tried | Builds | Not tried |
| Navigation (`TerraMap.Navigation`) | Tested | Not tried | Not tried | Not tried | Not tried |
| Avalonia, raster renderer | Tested | Tested | Not tried | Tested | Not tried |
| Avalonia, MapLibre renderer | Tested | Tested | Not tried | Not tried | Not tried |
| Avalonia, Mapbox renderer | - | - | - | Tested | Not written |
| .NET MAUI, raster renderer | - | Not tried | Not tried | Tested | Not tried |
| .NET MAUI, Mapbox renderer | - | - | - | Tested | Not written |
| Blazor Server, MapLibre | Tested in Chromium | Tested in Chromium | Not tried | Not tried | Not tried |
| Blazor Server, Mapbox | Loads, drawing not tested | Tested in Chromium | Not tried | Not allowed in apps | Not allowed in apps |
| Blazor WebAssembly and Hybrid | Not tried | Not tried | Not tried | Not tried | Not tried |

"Builds" means that it compiles into an app, but nobody has checked it there yet.

## Renderers

| | Raster | MapLibre | MapLibre in Blazor | Mapbox |
| --- | --- | --- | --- | --- |
| Raster tiles | Yes | Yes | Yes | Yes |
| Vector tiles | No | Yes | Yes | Yes |
| Markers, lines, polygons | Yes | Yes | Yes | Yes |
| Moving markers (`TerraMap.Markers`) | Yes | Not tested | Yes | Not tested |
| Popups and pins | Not written | Not written | Yes, in Blazor | Yes, in Blazor |
| Clustering | No | Yes | Yes | Yes |
| Bearing | Yes | Yes | Yes | Yes |
| Pitch | No | Yes | Yes | Yes |
| Camera animations | No | Yes | Yes | Yes |

A renderer throws an exception if you ask for something that it can't do. `Capabilities` tells you before.

## Providers

| | OpenStreetMap | OSRM | Valhalla | Nominatim | Mapbox |
| --- | --- | --- | --- | --- | --- |
| Tiles | Yes | - | - | - | Yes |
| Offline regions | On your own server | - | - | - | No |
| Routes | - | Yes | Yes, also for trucks | - | Yes |
| Travel-time tables | - | Yes | No | - | Yes |
| Matching traces to roads | - | Yes | No | - | Yes |
| Addresses and places | - | - | - | Yes | Yes |

The OSRM, Valhalla and Nominatim providers are tested against real servers with a small made-up town. The Mapbox provider is tested against an imitation of its server, not with a real token. The public OpenStreetMap server hasn't been tested.

## Known limits

- Navigation has been tested with generated location traces, not with recorded ones or on the road.
- The .NET bindings of MapLibre are an early version, so an update can break them. TerraMap pins the exact version.
- On Linux, the MapLibre renderer needs a Vulkan driver.
