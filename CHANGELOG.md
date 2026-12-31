# Changelog

Versions follow [Semantic Versioning](https://semver.org). Before 1.0, a minor version can break your code.

## Unreleased

Nothing yet.

## 0.1.0-preview.2

### Fewer packages

The 25 packages of `0.1.0-preview.1` are now eight, and most apps need only one or two. Remove the old packages from your project and install the one that replaces them. Namespaces and classes stay the same.

| Remove | Install |
| --- | --- |
| `TerraMap.Abstractions`, `TerraMap.Markers`, `TerraMap.Navigation`, `TerraMap.Views`, `TerraMap.Rendering.MapLibre.Styles`, `TerraMap.Providers.LocationFeed`, `TerraMap.Providers.Nominatim`, `TerraMap.Providers.OpenStreetMap`, `TerraMap.Providers.Osrm`, `TerraMap.Providers.Valhalla`, `TerraMap.Providers.Vroom` | `TerraMap.Core`, which you also get with the map packages |
| `TerraMap.Avalonia.Android` | `TerraMap.Avalonia` |
| `TerraMap.Maui.Android` | `TerraMap.Maui` |
| `TerraMap.Rendering.Skia` | `TerraMap.Rendering.Raster`, which you also get with the map packages |
| `TerraMap.Providers.Mapbox.Android`, `TerraMap.Rendering.Mapbox`, `TerraMap.Rendering.Mapbox.Android` | `TerraMap.Providers.Mapbox` |

`TerraMap.Avalonia`, `TerraMap.Maui`, `TerraMap.Blazor`, `TerraMap.Core`, `TerraMap.Providers.Mapbox`, `TerraMap.Rendering.MapLibre`, `TerraMap.Rendering.Raster` and `TerraMap.Bindings.Mapbox.Android` keep their names. Don't mix versions: an old package next to a new one gives you the same classes twice.

### Shorter setup

- `UseOpenStreetMap`, `UseOsrm`, `UseValhalla`, `UseVroom`, `UseNominatim`, `UseNavigation`, `UseMapbox` and `UseMapboxAndroid` set up a provider in one line.
- `UseTerraMap` and `AddTerraMap` accept these settings directly.
- Set `TerraMapClient` on a `MapComponent` to show its tiles. The component creates and disposes the renderer.

### Fixes

- A map without an `InitialCamera` shows the whole world. Before, the raster renderer refused it.

### Everything in the previews

- The engine: tiles with a memory and a disk cache, routes, travel-time tables, road matching, addresses, places, locations, geofences, offline regions and turn-by-turn navigation.
- Providers for OpenStreetMap, OSRM, Valhalla, Nominatim, Mapbox and locations that the app passes in.
- Logistics: the best order of stops for one vehicle, plans for a whole fleet with VROOM, with breaks for drivers, and routes and fleet plans that respect the height, weight and other limits of a truck.
- A sample that starts OSRM and VROOM in Docker with .NET Aspire and plans deliveries.
- Map controls for Avalonia, Blazor and .NET MAUI.
- Markers and moving vehicles, which move smoothly, turn and update one at a time.
- A camera that follows a vehicle until the user moves the map, with north or the way ahead up.
- The route of a vehicle, with the part that it has driven in another color.
- The locations of many vehicles at once, and alerts when one enters or leaves a zone.
- Popups and pins for Avalonia, Blazor and .NET MAUI. A popup can have your own content and follow a moving vehicle, and a pin lets the user choose a place, such as a pickup point.
- Map styles that change while the map is shown: streets, terrain, satellite, light, dark or your own. The camera and everything that the app drew stay.
- Mapbox's Standard styles can show the light of the day, dawn, dusk or night, detailed buildings, and the lanes of the roads. A route can lie on the ground, with trees and buildings in front of it.
- Avalonia controls can lie over a native map on Android, such as Mapbox.
- Without an internet connection, a Mapbox map in Avalonia and .NET MAUI says so, and it loads when the connection returns. A raster map loads its missing tiles then.
- Every renderer reports taps on the map with their coordinate.
- Every renderer reports tiles that can't be loaded, for example because the server refuses them.
- Renderers for raster tiles, MapLibre and Mapbox.
- Bindings for the Mapbox SDKs for Android.
- Search with suggestions as the user types, routes, road matching and turn-by-turn navigation on Android through Mapbox's own SDKs.
