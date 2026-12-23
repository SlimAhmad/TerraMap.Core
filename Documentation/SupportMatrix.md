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
| Blazor Server, Mapbox | Tested in Chromium | Tested in Chromium | Not tried | Not allowed in apps | Not allowed in apps |
| Blazor WebAssembly and Hybrid | Not tried | Not tried | Not tried | Not tried | Not tried |

"Builds" means that it compiles into an app, but nobody has checked it there yet.

## Renderers

| | Raster | MapLibre | MapLibre in Blazor | Mapbox |
| --- | --- | --- | --- | --- |
| Raster tiles | Yes | Yes | Yes | Yes |
| Vector tiles | No | Yes | Yes | Yes |
| Markers, lines, polygons | Yes | Yes | Yes | Yes |
| Moving markers (`TerraMap.Markers`) | Yes | Yes | Yes | Yes in Blazor, not tried on Android |
| Route with its travelled part in another color | Yes | Yes | Yes | Yes in Blazor, not tried on Android |
| Camera that follows a marker | Yes, without pitch | Yes | Yes | Yes in Blazor, not tried on Android |
| Popups and pins | Yes | Yes, not tried on Android | Yes | Yes |
| Change the map style | Raster tiles only | Yes | Yes | Yes in Blazor, not tried on Android |
| Night light | No | No | No | Yes |
| 3D objects, detailed buildings and lanes | No | No | No | Yes in Blazor, not seen on Android |
| Clustering | No | Yes | Yes | Yes |
| Bearing | Yes | Yes | Yes | Yes |
| Pitch | No | Yes | Yes | Yes |
| Camera animations | No | Yes | Yes | Yes |

A renderer throws an exception if you ask for something that it can't do. `Capabilities` tells you before.

## Providers

| | OpenStreetMap | OSRM | Valhalla | VROOM | Nominatim | Mapbox |
| --- | --- | --- | --- | --- | --- | --- |
| Tiles | Yes | - | - | - | - | Yes |
| Offline regions | On your own server | - | - | - | - | No |
| Routes | - | Yes | Yes, also for trucks | - | - | Yes |
| Vehicle limits in routes | - | No | All for trucks, height and width for cars | - | - | Height, width and weight |
| Stop ordering for one vehicle | - | Yes | Yes | - | - | Yes, up to 12 stops |
| Fleet plans | - | - | - | Yes, with breaks | - | No |
| Travel-time tables | - | Yes | Yes, also for trucks | - | - | Yes |
| Vehicle limits in travel-time tables and fleet plans | - | No | All for trucks, height and width for cars | With the tables of Valhalla | - | No |
| Matching traces to roads | - | Yes | No | - | - | Yes |
| Addresses and places | - | - | - | - | Yes | Yes |

The OSRM, Valhalla, VROOM and Nominatim providers are tested against real servers with a small made-up town. The Mapbox provider is tested against an imitation of its server, not with a real token. In the Android package that uses Mapbox's Search and Navigation SDKs, suggestions, routes and simulated trips ran on an emulator with a real token. Address search, road matching, real GPS and phones haven't been tried. The public OpenStreetMap server hasn't been tested.

## Known limits

- Vehicle limits apply to routes, navigation, travel-time tables and fleet plans, not to stop ordering.
- Breaks in fleet plans go by the time of day, not by how long a driver has driven.
- Valhalla 3.3.0 can order stops badly if they are exactly on a crossing.
- Navigation has been tested with generated location traces, not with recorded ones or on the road.
- The .NET bindings of MapLibre are an early version, so an update can break them. TerraMap pins the exact version.
- On Linux, the MapLibre renderer needs a Vulkan driver.
