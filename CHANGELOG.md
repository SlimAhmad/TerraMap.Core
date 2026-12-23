# Changelog

Versions follow [Semantic Versioning](https://semver.org). Before 1.0, a minor version can break your code.

## Unreleased

The first version. Nothing is published on NuGet yet.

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
