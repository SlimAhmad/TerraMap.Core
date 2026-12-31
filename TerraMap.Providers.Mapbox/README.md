# TerraMap.Providers.Mapbox

Mapbox for TerraMap: tiles, routes, stop ordering, travel times, road matching, addresses and places. On Android, it also has the map, search and turn-by-turn navigation of Mapbox's own SDKs.

```csharp
terraMapConfiguration.UseMapbox(accessToken);               // desktop, web and servers
terraMapConfiguration.UseMapboxAndroid(mapboxAndroidProviders); // Android
```

You need a Mapbox account and an access token. Mapbox's terms set these limits:

- Use `UseMapbox` on desktop, web and servers only. Mobile apps must use Mapbox's mobile SDKs, so use `UseMapboxAndroid` and `AndroidMapboxMapRenderer` there.
- Don't store routes, stop orders, travel times or search results.
- Keep the Mapbox logo and the credits visible.
- Apps that are used in vehicles need an additional licence from Mapbox.

Routes with the driving profile respect the height, width and weight of a vehicle.

The HTTP providers haven't been tested with a real token yet. On an Android emulator, the map, suggestions, routes and simulated trips ran with a real token. Address search, road matching, real GPS and phones haven't been tried. There is no iOS part yet.

On Android, your build downloads the SDKs from Mapbox, so it needs Java 17 or later.

TerraMap is a .NET mapping engine that works with any map provider. Read the [documentation](https://github.com/SlimAhmad/TerraMap.Core#readme) and the [notices of the code that it includes](https://github.com/SlimAhmad/TerraMap.Core/blob/main/THIRD-PARTY-NOTICES).
