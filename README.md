# TerraMap

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="Assets/terramap-logo-dark.svg">
  <img alt="TerraMap logo" src="Assets/terramap-logo-light.svg" height="96">
</picture>

TerraMap is a .NET mapping engine that doesn't depend on any one map provider. It's built for fleet, logistics and GIS apps on Avalonia, .NET MAUI and Blazor, and it follows [The Standard](https://github.com/hassanhabib/The-Standard).

**Status:** phase 6. TerraMap has map components for Avalonia, .NET MAUI and Blazor, and an engine for routes, travel times, address and place search, geofences, offline tiles and turn-by-turn navigation. The Mapbox bindings for iOS are written but not built yet. The packages on NuGet are previews.

## Choose your packages

Most apps install one or two packages:

| Your app | Install |
| --- | --- |
| Avalonia | `TerraMap.Avalonia` |
| .NET MAUI | `TerraMap.Maui` |
| Blazor | `TerraMap.Blazor` |
| A server, or any app without a map | `TerraMap.Core` |

Each of them brings the engine, markers, navigation, and the providers for OpenStreetMap, OSRM, Valhalla, VROOM and Nominatim. Add another package only for these:

- `TerraMap.Providers.Mapbox` for Mapbox. On Android, it also has the map and the providers that use Mapbox's own SDKs.
- `TerraMap.Rendering.MapLibre` for vector tiles, bearing and pitch in a desktop app. It downloads about 150 MB of native libraries.

You get `TerraMap.Rendering.Raster` and `TerraMap.Bindings.Mapbox.Android` with the others. If you used `0.1.0-preview.1`, the [changelog](CHANGELOG.md) lists which package replaces each old one.

## Show a map in Avalonia

Install `TerraMap.Avalonia`, then create a client with the providers that you want:

```csharp
using TerraMap.Setups;

var terraMapConfiguration = new TerraMapConfiguration { TileStorageFilePath = "tiles.db" };
terraMapConfiguration.UseOpenStreetMap("MyApp/1.0");
var terraMapClient = new TerraMapClient(terraMapConfiguration);
```

Put a `MapComponent` on the page, and give it the client. Its children appear over the map:

```xml
<components:MapComponent x:Name="Map" />
```

```csharp
Map.TerraMapClient = terraMapClient;
```

The component creates a raster renderer, adds the tiles of the client below your layers, and shows progress, an error text and the credits. Add your own sources and layers to `Map.Renderer` when it raises `Ready`, with an `Order` of 1 or more.

- Drag the map to move it, and pinch it or turn the mouse wheel to zoom. Two quick taps on one place zoom in. To turn it, turn two fingers on it, or drag left or right with the right mouse button.
- With the focus on the map, the arrow keys move it, and + and - zoom.
- Screen readers call it "Map". Set `AutomationProperties.Name` on the `MapComponent` to say what it shows.
- Don't cover the credits in the corner of the map. OpenStreetMap requires them to be visible.
- To build your own layout, use the `MapBase` and `MapAttributionBase` controls that the component is made of.
- The public OpenStreetMap servers are for light use and don't allow bulk downloads. Read their [tile usage policy](https://operations.osmfoundation.org/policies/tiles/), or set `TileUrlTemplate` to your own server.
- The raster renderer doesn't support pitch, clustering, vector tiles or camera animations. It throws `RasterMapRendererValidationException` if you ask for them.
- The component disposes the renderer that it created. Your app disposes the client after that.

To choose the renderer or its settings yourself, set these three properties instead of `TerraMapClient`. Your app then disposes the renderer before the client. `MapSourceId` is the key of the client in `TerraMapClients`:

```csharp
var rasterMapRendererConfiguration = new RasterMapRendererConfiguration();
rasterMapRendererConfiguration.TerraMapClients["streets"] = terraMapClient;

Map.MapViewService = terraMapClient.CreateMapViewService();
Map.MapSourceId = "streets";
Map.Renderer = new RasterMapRenderer(rasterMapRendererConfiguration);
```

[TerraMap.Samples.Avalonia](TerraMap.Samples.Avalonia) is a complete app:

```bash
dotnet run --project TerraMap.Samples.Avalonia
```

Press **Try navigation** to drive a simulated trip in Lagos: search for a place or click the map, and press Start. The trip starts at your location, or at another place that you search for. Routes come from the public OSRM demo server and places from OpenStreetMap's Nominatim server, which are only for trying things out. [TerraMap.Samples.Avalonia.Android](TerraMap.Samples.Avalonia.Android) has the same page on a **Navigation** tab, and guides you with your phone's GPS and voice.

Set `TERRAMAP_STYLE_URL` to start with a MapLibre style, or `TERRAMAP_TILE_URL` to use another tile server, for example `http://localhost:8080/data/tiles/{z}/{x}/{y}.png`.

### Vector tiles, bearing and pitch

Install `TerraMap.Rendering.MapLibre` and use a `MapLibreMapRenderer` in the same control. It draws with MapLibre Native, and adds vector tiles, bearing, pitch, clustering and camera animations:

```csharp
var mapLibreMapRendererConfiguration = new MapLibreMapRendererConfiguration();
mapLibreMapRendererConfiguration.TerraMapClients["streets"] = terraMapClient;
var mapLibreMapRenderer = new MapLibreMapRenderer(mapLibreMapRendererConfiguration);
```

Set `StyleUrl` to start with a MapLibre style. The renderer has been tested on Linux only.

## Show a map in .NET MAUI

Install `TerraMap.Maui`, and set up TerraMap in `MauiProgram`:

```csharp
using TerraMap.Maui;
using TerraMap.Setups;

builder.UseMauiApp<App>().UseTerraMap(terraMapConfiguration => terraMapConfiguration
    .UseOpenStreetMap("MyApp/1.0")
    .UseOsrm("https://osrm.example.com"));
```

Pages can then ask for `ITerraMapClient` in their constructors. Put the `MapComponent` of `TerraMap.Maui.Views.Components` on the page, and set its `TerraMapClient`. It has the same properties as in Avalonia. Set `MapDescription` to say to screen readers what the map shows.

[TerraMap.Samples.Maui](TerraMap.Samples.Maui) is a complete app for Android. With a phone or an emulator connected:

```bash
dotnet workload install maui-android
dotnet build TerraMap.Samples.Maui --target:Run
```

Its **Navigation** tab guides you with your phone's GPS and voice: search for a place or tap the map, and press Start. Switch on **Simulate the drive** to try it without moving. A trip that starts at another place than your location is always simulated. Routes come from the public OSRM demo server and places from OpenStreetMap's Nominatim server, which are only for trying things out. With a [Mapbox token](#show-a-mapbox-map-on-android), they come from Mapbox instead.

The sample runs on an Android emulator, but hasn't been tried on a phone yet. The control itself has no Android code, so it should also work on Windows, iOS and Mac Catalyst. None of them has been tried.

## Show a map in Blazor

Install `TerraMap.Blazor`, and set up TerraMap in `Program.cs`:

```csharp
using TerraMap.Setups;
using TerraMap.Views;

builder.Services.AddTerraMap(terraMapConfiguration => terraMapConfiguration
    .UseOpenStreetMap("MyApp/1.0"));
```

Show the map with the `MapComponent` component. It fills its parent, so give the parent a height:

```razor
@inject ITerraMapClient TerraMapClient

<div style="height: 400px">
    <MapComponent TerraMapClient="TerraMapClient" Ready="AddMapAsync" />
</div>
```

- Add your sources and layers in `Ready`, with the same calls as in Avalonia.
- The map needs an interactive render mode. It has been tested with Blazor Server, not yet with WebAssembly or Blazor Hybrid.
- Tiles of a `TerraMapClient` pass through .NET, so with Blazor Server your server downloads and caches them. The browser downloads a `StyleUrl` itself, so don't put a secret in it.
- Set `aria-label` on the component to say to screen readers what the map shows. With the focus on the map, the arrow keys move it, and + and - zoom.
- To turn the map, turn two fingers on it, or drag left or right with the right mouse button.
- The component creates a MapLibre renderer and disposes it. To choose the renderer yourself, create one for each map, and dispose it with the page:

```razor
<MapComponent Renderer="this.webMapRenderer"
              MapViewService="this.mapViewService"
              MapSourceId="streets" />
```

```csharp
var mapLibreWebMapRendererConfiguration = new MapLibreWebMapRendererConfiguration();
mapLibreWebMapRendererConfiguration.TerraMapClients["streets"] = terraMapClient;
this.webMapRenderer = new MapLibreWebMapRenderer(mapLibreWebMapRendererConfiguration, jsRuntime);
this.mapViewService = terraMapClient.CreateMapViewService();
```

[TerraMap.Samples.Blazor](TerraMap.Samples.Blazor) is a complete app. Start it and open http://localhost:5180:

```bash
dotnet run --project TerraMap.Samples.Blazor
```

It reads the same two environment variables as the Avalonia sample.

### Use Mapbox instead

You need a Mapbox account. Create this renderer, and set it as `Renderer` instead of the MapLibre one:

```csharp
var mapboxWebMapRendererConfiguration = new MapboxWebMapRendererConfiguration();

mapboxWebMapRendererConfiguration.AccessToken =
    Environment.GetEnvironmentVariable("TERRAMAP_MAPBOX_TOKEN");

this.webMapRenderer = new MapboxWebMapRenderer(mapboxWebMapRendererConfiguration, jsRuntime);
```

- Use a public token (`pk.`). The browser receives it, so limit it to your website's address in your Mapbox account.
- The map starts with the Mapbox Standard style. Set `StyleUrl` to start with another one, or [change it later](#map-styles).
- Mapbox's licence doesn't let TerraMap include Mapbox GL JS, so the browser downloads it from Mapbox. `LibraryUrl` sets the version.
- Mapbox bills your account for each map that loads. Its terms also need the logo and the credits to stay visible, and don't allow this renderer in mobile apps.
- A content security policy must allow `https://*.mapbox.com`, `blob:` workers, and `data:` in `connect-src` if a `TerraMapClient` supplies tiles.

Set `TERRAMAP_MAPBOX_TOKEN` to show Mapbox in the sample. With the variable set, the browser tests also check what Mapbox draws:

```bash
dotnet test TerraMap.Blazor.Tests.Acceptance
```

## Show a Mapbox map on Android

Install `TerraMap.Providers.Mapbox`. Its `AndroidMapboxMapRenderer` draws a TerraMap map with the Mapbox Maps SDK. Create it on the main thread, in an activity:

```csharp
var configuration = new MapboxMapRendererConfiguration();
configuration.AccessToken = accessToken;
var renderer = new AndroidMapboxMapRenderer(configuration, context: this);
SetContentView(renderer.View);
await renderer.InitializeAsync(mapState);
```

- To show it in a `MapComponent`, call `UseTerraMapAndroid()` on the app builder, and set `Renderer`. The method is in the namespace `TerraMap.Maui.Android` or `TerraMap.Avalonia.Android`. The component then calls `InitializeAsync` itself.
- In Avalonia and MAUI, put your own controls over the map as usual, such as a floating button that comes after the `MapComponent` in a `Grid`. A touch goes to the control that is on top, and to the map elsewhere.
- Keep the bottom left corner of the map free. Mapbox shows its logo and an info button there, and its terms require them to stay visible. In Avalonia, they also show above your controls.
- TerraMap turns off the scale bar and the compass of the SDK, because they would lie over your controls. To show the scale bar, set `ScaleBarUtils.GetScaleBar((MapView)renderer.View).Enabled` to true.
- In Avalonia, the map lies under everything that Avalonia draws. Once you call `UseTerraMapAndroid()`, other Android views with a surface of their own, such as a video player, also lie under Avalonia.
- [TerraMap.Samples.Maui](TerraMap.Samples.Maui) and [TerraMap.Samples.Avalonia.Android](TerraMap.Samples.Avalonia.Android) show Mapbox if `TERRAMAP_MAPBOX_TOKEN` is set when you build them. Search, routes and navigation then use Mapbox's SDKs too, with suggestions while you type. The token becomes part of the app.
- It takes the same sources, layers and images as the other renderers, and `TerraMapClients` can supply tiles.
- TerraMap uses the HTTP interceptor of the Mapbox SDK for those tiles. The SDK has only one, so your app can't set its own.
- It runs in both samples on an Android emulator, but hasn't been tried on a phone yet.

## Search and navigate with Mapbox on Android

On Android, `TerraMap.Providers.Mapbox` gives TerraMap search, routes and turn-by-turn navigation through Mapbox's Search and Navigation SDKs. Create one for the whole app:

```csharp
var mapboxAndroidProviders = new MapboxAndroidProviders(
    new MapboxAndroidConfiguration
    {
        AccessToken = accessToken,
        VoiceProvider = voiceProvider
    },
    context);

terraMapConfiguration.UseMapboxAndroid(mapboxAndroidProviders);
```

- Search suggests places while the user types. `PlaceClient.RetrievePlaceSuggestionsAsync` gets the suggestions, and `RetrievePlaceAsync` gets the place of the one that the user picks. Only the newest suggestions can be picked.
- Navigation uses the phone's location, so ask for the location permission first. Set `LocationProvider` to use locations of your own, such as those of a test drive.
- Mapbox plans the route of a trip itself, from where the phone is. It ignores the `Route` of the request.
- Set `IsBackgroundNavigationAllowed` to go on while the app is in the background. The app then needs the `FOREGROUND_SERVICE_LOCATION` permission.
- When road matching fails, Mapbox's SDK doesn't say whether the trace matches no roads or the connection failed. TerraMap reports both as a dependency error.
- Travel-time tables and the best order of stops aren't available, because Mapbox's phone SDKs don't have them.
- Mapbox's terms forbid storing the results, and its logo and credit must stay visible. Apps that are used in vehicles need an additional licence.
- Suggestions, routes and simulated trips ran on an Android emulator. Address search, road matching, real GPS and phones haven't been tried yet.

## Use the Mapbox SDKs on Android

`TerraMap.Bindings.Mapbox.Android` binds the Mapbox Maps 11.37.0, Navigation 3.37.0 and Search 2.37.0 SDKs for `net11.0-android`. It exposes Mapbox's own API, not TerraMap's:

```csharp
MapboxOptions.AccessToken = accessToken;
SetContentView(new MapView(this));
```

- The package contains no Mapbox files. Your build downloads the SDKs from Mapbox, so it needs Java 17 or later and an internet connection. It doesn't need a download token.
- The app needs a public Mapbox token (`pk.`) at run time.
- Left out: Navigation's `internal` packages, and Mapbox's older HTTP clients, such as Matrix. On phones, Mapbox's terms require its mobile SDKs.
- The Maps, Navigation and Search SDKs run on an Android emulator. Nothing has been tried on a phone yet.

To move to a newer release, change the three versions in `TerraMap.Bindings.Mapbox.Android.targets`. The build fails if they don't belong together.

The bindings are adapted from [mapbox-for-dotnet](https://github.com/matthewrdev/mapbox-for-dotnet) by Matthew Robbins, which continues the work of Tuyen Vu Duc. See [THIRD-PARTY-NOTICES](THIRD-PARTY-NOTICES).

## Use the engine without a map

TerraMap hosts nothing. You give it a tile provider, which is a class that implements `ITileProvider`:

```csharp
var terraMapConfiguration = new TerraMapConfiguration();
terraMapConfiguration.TileProvider = new MyTileProvider();

await using var terraMapClient = new TerraMapClient(terraMapConfiguration);

Tile tile = await terraMapClient.TileClient.RetrieveTileAsync(
    new TileCoordinate { Zoom = 10, X = 511, Y = 340 },
    cancellationToken);
```

Invalid, unsupported or missing tiles throw `TileClientValidationException`. Provider failures and timeouts throw `TileClientDependencyException`. Cancelling the token throws `OperationCanceledException`.

## Routes, search and navigation

TerraMap hosts nothing here either. Set the providers that you want in `TerraMapConfiguration`. Each one connects to a server or an account of yours:

| Method | Provides | Needs |
| --- | --- | --- |
| `UseOsrm` | Routes, stop ordering, travel-time tables, matching traces to roads | An OSRM server for each way to travel |
| `UseValhalla` | Routes, stop ordering and travel-time tables, also for trucks | A Valhalla server |
| `UseVroom` | Plans for a fleet of vehicles | A VROOM server, which needs a routing server such as OSRM |
| `UseNominatim` | Addresses and places | A Nominatim server |
| `UseMapbox`, in the package `TerraMap.Providers.Mapbox` | Tiles, and all of the above except fleet plans and the truck profile | A Mapbox token |
| `LocationFeedProvider` | Locations of the device or of many vehicles, which your app passes in | Nothing |
| `UseNavigation` | Turn-by-turn navigation on top of the providers above | A route provider and a location provider |

```csharp
var locationFeedProvider = new LocationFeedProvider(new LocationFeedConfiguration());
var terraMapConfiguration = new TerraMapConfiguration();

terraMapConfiguration.UseOsrm("http://localhost:5000")
    .UseNominatim(serverUrl: "http://localhost:8080", userAgent: "MyApp/1.0")
        .UseNavigation(locationFeedProvider);
```

Call `UseNavigation` after the method that sets the routes. Each method also takes the full settings of its provider, such as an `OsrmConfiguration` with a server for each way to travel.

Pass every location of the device to `locationFeedProvider.AddLocationAsync`. Then start a trip, and ask for its progress until it arrives:

```csharp
NavigationSession navigationSession =
    await terraMapClient.NavigationClient.StartNavigationSessionAsync(navigationRequest, cancellationToken);

NavigationProgress navigationProgress =
    await terraMapClient.NavigationClient.RetrieveNavigationProgressAsync(navigationSession.Id, cancellationToken);
```

- The engine asks for a new route when the traveller leaves the old one. Running trips are kept in memory only.
- To speak the instructions, pass a `voiceProvider` to `UseNavigation`. TerraMap doesn't include one yet. [PhoneVoiceBroker](TerraMap.Samples.Maui/Brokers/Voices/PhoneVoiceBroker.cs) in the MAUI sample speaks with the phone's voice.
- Navigation has been tested with generated location traces, not with recorded ones or on the road. Don't rely on it for safety.
- `CapabilityClient` tells what the providers that you set can do.
- `OfflineRegionClient` downloads tiles only if the tile provider allows it. The public OpenStreetMap servers and Mapbox don't. If your own tile server does, set `IsOfflineDownloadAllowed` in `OpenStreetMapConfiguration`.

If you use Mapbox for this:

- Use `UseMapbox` on desktop, web and servers only. In mobile apps, Mapbox's terms require its mobile SDKs. On Android, use `UseMapboxAndroid`. The iOS part isn't written yet.
- Don't store routes, travel times or search results. The terms don't allow it.
- Apps that are used in vehicles need an additional licence from Mapbox.

## Markers and moving vehicles

`MarkerClient` in the namespace `TerraMap.Markers` shows markers on any TerraMap map and moves them. Create one `MarkerClient` for a map, and add the images of the markers to the renderer:

```csharp
await mapRenderer.AddOrUpdateImageAsync(
    new MapImage { Id = "car", Content = carImage, PixelRatio = 2 },
    cancellationToken);

await using var markerClient = new MarkerClient(
    mapRenderer,
    new MarkerConfiguration { MovementDuration = TimeSpan.FromSeconds(2) });
```

Pass a marker whenever a vehicle has a new position:

```csharp
var car = new MarkerAnnotation
{
    Id = "driver-42",
    Coordinate = new Coordinate { Latitude = 6.5244, Longitude = 3.3792 },
    ImageId = "car"
};

await markerClient.AddOrModifyMarkersAsync([car], cancellationToken);
```

- The car glides to its new position. Set `MovementDuration` to about the time between two positions, so that it doesn't stop in between.
- The car turns to face the way it moves. The front of the image must point up. Set `Rotation` to turn it yourself, for example with the heading from the GPS.
- One call can move many vehicles. Pass only the ones that changed. In Blazor, only their positions go to the browser, which animates them.
- Taps come from the `FeatureTapped` event of the renderer. `LayerId` is the one in `MarkerConfiguration`, and `FeatureId` is the id of the marker.
- TerraMap doesn't send positions between phones. Your app passes them through its own server, for example with SignalR.

To keep a vehicle in the middle of the map while it drives, let the camera follow it:

```csharp
markerClient.FollowingStopped += (_, _) => ShowFollowButton();

await markerClient.FollowMarkerAsync(
    new MarkerCamera { MarkerId = "driver-42", Zoom = 16, Pitch = 45, IsHeadingUp = true },
    cancellationToken);
```

- `IsHeadingUp` turns the map so that the vehicle drives up the screen, which suits a driver. False keeps north up, which suits a rider.
- The camera lets go when the user moves the map, and `FollowingStopped` occurs. Call `FollowMarkerAsync` again to go back to the vehicle, for example from a button. `StopFollowingAsync` lets go from code.
- The raster renderer has no pitch, so leave `Pitch` at 0 there.

To show the route of a vehicle, pass its line. The part that the vehicle has driven gets its own color, and it grows while the vehicle moves:

```csharp
await markerClient.AddOrModifyRouteAsync(
    new MarkerRoute { MarkerId = "driver-42", Coordinates = route.Path.Coordinates },
    cancellationToken);
```

- `RemainingColor`, `TravelledColor` and `Width` change how the route looks.
- A vehicle that is more than 50 meters from its route keeps its progress until it is back. If it has taken another way, get a new route from your route provider and pass it with the same call.
- `RemoveRouteByMarkerIdAsync` removes the route. Removing the marker removes it too.

The Blazor sample shows both cases. Open http://localhost:5180/cars for many cars in Lagos, and http://localhost:5180/ride for one ride that the rider and the driver watch at the same time. The positions are simulated.

## Many drivers and zone alerts

Follow every driver of a ride-hailing or delivery app, and get an alert when one enters or leaves a zone. Both work without a map, so they can run on your server or in the dispatcher's app.

`VehicleLocationFeedProvider` keeps the newest location of each vehicle. TerraMap doesn't carry locations from the phones of the drivers to your app. Send them your own way, for example with SignalR, and add them to the feed:

```csharp
var vehicleLocationFeedProvider =
    new VehicleLocationFeedProvider(new VehicleLocationFeedConfiguration());

var terraMapClient = new TerraMapClient(new TerraMapConfiguration
{
    VehicleLocationProvider = vehicleLocationFeedProvider
});

await vehicleLocationFeedProvider.AddVehicleLocationsAsync(vehicleLocations, cancellationToken);
```

Then ask for the vehicles that moved. The first call returns all of them, and each later call waits until one has changed:

```csharp
var vehicleLocationRequest = new VehicleLocationRequest();

while (true)
{
    VehicleLocationUpdate vehicleLocationUpdate =
        await terraMapClient.VehicleLocationClient.RetrieveVehicleLocationsAsync(
            vehicleLocationRequest,
            cancellationToken);

    List<GeofenceAlert> geofenceAlerts =
        await terraMapClient.GeofenceAlertClient.TrackVehicleLocationsAsync(
            new GeofenceAlertRequest
            {
                Geofences = zones,
                VehicleLocations = vehicleLocationUpdate.VehicleLocations
            },
            cancellationToken);

    vehicleLocationRequest.ChangedAfterVersion = vehicleLocationUpdate.Version;
}
```

- To show the vehicles, pass them on to a `MarkerClient` as described above.
- Call `RemoveVehicleLocationByIdAsync` when a driver goes offline. The next update names the vehicle in `RemovedVehicleIds`. Then call `RemoveVehicleByIdAsync` of the `GeofenceAlertClient`, so that it forgets the vehicle.
- A zone is a polygon or a circle. A vehicle that is first seen inside a zone counts as entered.
- A vehicle has left when it is more than 20 meters outside, so that a parked one doesn't cause alerts again and again. Change that with `LeaveMarginInMeters`.
- Each alert is returned once. Ask from one place in your app, and pass the alerts on from there.
- The feed and the alerts are kept in memory only. After a restart, the vehicles in a zone count as entered again. On a phone, alerts come only while the app is running.

The Blazor sample shows 48 simulated drivers and the alerts of four zones in Lagos at http://localhost:5180/drivers.

## Map styles

Every renderer implements `IStyledMapRenderer`, which changes the look of the map while it's shown. Mapbox comes with a list of styles:

```csharp
await styledMapRenderer.SetStyleAsync(MapStyleType.Terrain);
```

`MapStyles` lists what the renderer offers, for example for a menu. For the other renderers, fill the list yourself, because their styles come from the servers that you choose:

```csharp
mapLibreMapRendererConfiguration.MapStyles =
[
    new MapStyle { Id = "terrain", Name = "Terrain", Type = MapStyleType.Terrain, TileSourceId = "topographic" },
    new MapStyle { Id = "dark", Name = "Dark", Type = MapStyleType.Dark, StyleUrl = "https://tiles.openfreemap.org/styles/dark" }
];
```

A style has one of these:

| | Raster | MapLibre | Mapbox |
| --- | --- | --- | --- |
| `TileSourceId`: the raster tiles of one of your `TerraMapClients` | Yes | Yes | Yes |
| `StyleUrl` or `StyleJson`: a style in the MapLibre or Mapbox format | No | Yes | Yes |
| `StyleUrl` that starts with `mapbox://` | No | No | Yes |

The list that comes with Mapbox:

| Type | Style of Mapbox |
| --- | --- |
| `Streets` | Standard |
| `Terrain` | Outdoors |
| `Satellite` | Satellite |
| `SatelliteStreets` | Standard Satellite |
| `Light` | Light |
| `Dark` | Dark |

- The camera stays, and so do the sources, layers and images that your app added. They're drawn above the new style.
- If the new style can't be loaded, the map keeps the one that it had and `SetStyleAsync` throws an exception. The same happens for a type that no style in the list has.
- Leave `MapSourceId` of `MapComponent` empty when you use styles. Its tiles are a layer of the app, so they would cover the style.
- Terrain means a map with relief and contour lines. TerraMap doesn't raise the ground in 3D itself.

### Night light and 3D with Mapbox

The two Standard styles of Mapbox can change their light and detail without loading again. The Mapbox renderers implement `IAdjustableMapRenderer` for this:

```csharp
var mapStyleOptions = new MapStyleOptions
{
    Light = MapLightType.Night,
    AreFacadesShown = true,
    AreLanesShown = true
};

await adjustableMapRenderer.SetStyleOptionsAsync(mapStyleOptions);
```

Set `StyleOptions` of the configuration to start with them.

| Option | What it shows | Without it |
| --- | --- | --- |
| `Light` | The light of the day, dawn, dusk or night | Day |
| `AreObjectsShown` | Buildings, trees and landmarks in 3D | Shown |
| `AreFacadesShown` | Detailed walls with windows | Not shown |
| `AreLanesShown` | Lanes, arrows and crossings on the road, in the cities where Mapbox has them | Not shown |

Standard has all of them. Standard Satellite only has the light. The other styles have none and ignore the options, but the renderer keeps them for the next style. `MapStyle.IsAdjustable` tells a menu which styles have options.

A map looks 3D when the camera is close and tilted. For a ride, follow the car like this when it starts:

```csharp
await markerClient.FollowMarkerAsync(
    new MarkerCamera { MarkerId = "driver-42", Zoom = 18, Pitch = 50, IsHeadingUp = true });
```

- Buildings and trees appear from zoom 16, lanes from zoom 18, and the arrows on the lanes from zoom 19.
- Keep the pitch at 50 or below to see the names of the streets ahead. Mapbox hides them when the map is tilted further, close to 60.
- Set `IsOnGround` of a `MarkerRoute` or a `MapLayer` to let trees, buildings and street names stand in front of it. Otherwise it's drawn over them.
- The colors of your layers stay the same in every light. To let the map darken a layer, set a lower value for its emissive strength, for example `["line-emissive-strength"] = 0.5`.
- Mapbox still offers Outdoors, Satellite, Light and Dark, but no longer develops them. It recommends the two Standard styles.

A server can also accept the style and refuse its tiles, for example because of your token. The map then stays empty, and `SetStyleAsync` doesn't throw. Every renderer has an event for that:

```csharp
mapRenderer.TileFailed += (sender, arguments) =>
    logger.LogWarning(
        "Tiles of {Source} can't be loaded: {Status}",
        arguments.TileFailure.SourceId,
        arguments.TileFailure.StatusCode);
```

- The event occurs for each tile, and not always on the UI thread.
- `StatusCode` is the answer of the server, such as 401 or 429. It's null if there was no answer, or if the map engine doesn't tell it. MapLibre in native apps and Mapbox on Android never do.
- A tile that the server doesn't have (404) isn't a failure, because many tile sets don't cover the whole world.
- Mapbox can refuse the satellite pictures with 429 if your account has no payment method, even when you've hardly used it.

The samples for Avalonia, Blazor and .NET MAUI have a list of styles, and say when tiles are refused.

## Popups and pickup points

Put a `PopupComponent` or a `PinComponent` inside `MapComponent`. Avalonia, Blazor and .NET MAUI have the same two controls. This is Blazor:

```razor
<MapComponent Renderer="this.webMapRenderer">
    <PopupComponent MarkerId="car-1" Title="Your driver" Text="Two minutes away" />

    <PopupComponent Coordinate="this.shop" CssClass="shop-popup">
        <ShopCard Shop="this.shop" />
    </PopupComponent>

    <PinComponent @bind-Coordinate="this.pickup" IsMovedByTap="true" Chosen="FindAddressAsync" />
</MapComponent>
```

- A popup stays at a coordinate, or follows a marker of `TerraMap.Markers` while it moves. For a feature of your own source, also set `MarkerSourceId`.
- Your own content replaces the title and the text. Set `HasFrame` to false to draw everything yourself.
- The user moves a pin by dragging it, or with a tap on the map if `IsMovedByTap` is set. In Avalonia and Blazor, the arrow keys move it too. `Coordinate` changes all the time while the pin moves, and `Chosen` occurs only when the user has chosen a place.
- For anything else that should happen at a tap, use the `MapTapped` event, which every renderer has.

This is Avalonia. .NET MAUI looks the same, except for the names of the colors:

```xml
<components:MapComponent x:Name="Map">
    <components:PopupComponent Coordinate="{Binding Shop}" Background="#10231A" Foreground="White">
        <local:ShopCard />
    </components:PopupComponent>

    <components:PinComponent Coordinate="{Binding Pickup}" IsMovedByTap="True" Chosen="FindAddress" />
</components:MapComponent>
```

| To change | Avalonia | Blazor | .NET MAUI |
| --- | --- | --- | --- |
| The box of the popup | `Background` | `--terramap-popup-background` | `FrameColor` |
| The text of the popup | `Foreground` | `--terramap-popup-color` | `TextColor`, not for your own view |
| The default pin | `Fill` | `--terramap-pin-color` | `PinColor` |

The samples for Avalonia and .NET MAUI let you choose a pickup point. The Blazor sample has a popup that follows a car at http://localhost:5180/cars, and a pickup point at http://localhost:5180/pickup.

## Deliveries and trucks

**One vehicle.** Give the stops in any order, and get the fastest order to visit them. OSRM, Valhalla and Mapbox can do it. Set `OptimizedRouteProvider`.

```csharp
OptimizedRoute optimizedRoute = await terraMapClient.OptimizedRouteClient.RetrieveOptimizedRouteAsync(
    new OptimizedRouteRequest { Stops = stops, Profile = RouteProfile.Driving, IsRoundTrip = true },
    cancellationToken);
```

**A whole fleet.** Give the vehicles and the jobs, and get which vehicle does which jobs, in what order and when. Set `FleetPlanProvider` to a `VroomFleetPlanProvider`.

```csharp
FleetPlan fleetPlan = await terraMapClient.FleetPlanClient.RetrieveFleetPlanAsync(
    new FleetPlanRequest { Vehicles = vans, Jobs = deliveries },
    cancellationToken);
```

- Vehicles can have working hours, capacities, skills such as a refrigerator, and a maximum number of stops.
- A job is a delivery, a pickup or both, with time windows, a load and a priority. Jobs that don't fit are in `UnassignedJobIds`.
- Drivers can have breaks. A break shows up in `Stops` with the type `Break` and without a location.

```csharp
van.Breaks =
[
    new FleetBreak
    {
        Duration = TimeSpan.FromMinutes(30),
        TimeWindows = [new TimeWindow { Start = noon, End = noon.AddHours(1) }]
    }
];
```

A break starts within one of its time windows, and without any it can be at any time of the working day, even right at the start. So for a rest after at most 4 hours of work, let the window end 4 hours after the working hours start. TerraMap doesn't count driving time, so check yourself that a plan follows the law on driving hours.

**Trucks.** Set `Vehicle` in a `RouteRequest` or a `NavigationRequest`, and the route avoids roads that don't allow it:

```csharp
routeRequest.Profile = RouteProfile.Trucking;
routeRequest.Vehicle = new RouteVehicle { HeightInMeters = 3.8, WeightInTonnes = 18 };
```

- If the provider can't respect a limit, you get an exception instead of a route that ignores it. `RouteCapabilities.VehicleLimits` tells you before.
- With Mapbox, use the driving profile. It respects height, width and weight.
- Stop ordering doesn't apply these limits.
- The route is only as good as the map data. Signs along the road always count more.

**Trucks in a fleet.** Set `RouteVehicle` of a `FleetVehicle`, and both its travel times and its line avoid those roads. Other vehicles of the plan can be without limits. VROOM doesn't know the limits, so TerraMap asks a route matrix provider and a route provider that do, such as Valhalla:

```csharp
var terraMapConfiguration = new TerraMapConfiguration
{
    FleetPlanProvider = new VroomFleetPlanProvider(vroomConfiguration),
    RouteMatrixProvider = new ValhallaRouteMatrixProvider(valhallaConfiguration),
    RouteProvider = new ValhallaRouteProvider(valhallaConfiguration)
};

truck.Profile = RouteProfile.Trucking;
truck.RouteVehicle = new RouteVehicle { HeightInMeters = 3.8, WeightInTonnes = 18 };
```

- Mapbox and OSRM have no travel-time tables with limits, so with them you get an exception.
- If a stop is on a street that the truck can't use, Valhalla takes it to the nearest road that it can use.
- Stops that are more than 400 km apart need a Valhalla server with a higher limit for its matrices.

[TerraMap.Samples.Logistics.AppHost](TerraMap.Samples.Logistics.AppHost) starts OSRM and VROOM in Docker, and a page that plans deliveries in Monaco for up to four vans. It needs Docker, and downloads the roads of Monaco from Geofabrik the first time:

```bash
dotnet run --project TerraMap.Samples.Logistics.AppHost
```

Open http://localhost:5190 when the page has started. To use the roads of another place, set the environment variable `OsmFilePath` to an `.osm.pbf` file, and change the deliveries in `MonacoDeliveries.cs`.

If the `osrm` container stops and says that Docker can't see the road data, the file is in a folder that isn't shared with Docker. Copy it to a folder that is, and set `OsmFilePath` to the copy.

## Build and test

You need the .NET 11 SDK. The integration tests also need Docker, because .NET Aspire starts tile, routing and search servers in containers. With `TERRAMAP_MAPBOX_TOKEN` set, they also ask Mapbox for routes, travel times, addresses and places. The MapLibre tests need a Vulkan driver, and the Blazor browser tests need Google Chrome, or another Chromium browser that `TERRAMAP_BROWSER_PATH` points to.

```bash
dotnet build
dotnet test
```

The Android projects have their own solution, `TerraMap.Mobile/TerraMap.Mobile.slnx`. They need the Android SDK, with `ANDROID_HOME` set to its folder, and the .NET workloads:

```bash
dotnet workload install android maui-android
dotnet test TerraMap.Bindings.Mapbox.Android.Tests.Acceptance
dotnet test TerraMap.Rendering.Mapbox.Android.Tests.Acceptance
dotnet test TerraMap.Providers.Mapbox.Android.Tests.Acceptance
```

The projects are packed into eight packages. [Directory.Build.targets](Directory.Build.targets) says which project goes into which package. With the Android workloads installed, create them all:

```bash
TerraMapAndroid=true dotnet pack TerraMap.Packages/TerraMap.Packages.slnx --output packages
```

`dotnet pack TerraMap.slnx` needs no Android workload. It leaves out the Android parts and the Mapbox bindings, so don't publish its packages.

The GitHub workflows are generated. Change `TerraMap.Infrastructure`, then regenerate them:

```bash
cd TerraMap.Infrastructure
dotnet build
cd bin/Debug/net11.0
dotnet TerraMap.Infrastructure.dll
```

## Service hierarchy

A unit test checks these rules for every service in every package:

| Layer | Depends on | Count |
| --- | --- | --- |
| Foundations | A broker | 1 |
| Processings | A foundation service | 1 |
| Orchestrations | All foundation services, or all processing services | 2 to 3 |
| Coordinations | Orchestration services | 2 to 3 |
| Managements | Coordination services | 2 to 3 |
| UberManagements | Management services | 2 to 3 |
| View services | A client | 1 |

The logging, date-time and geometry brokers are support brokers and don't count.

## Documentation

- [Repository audit](Documentation/Audit/RepositoryAudit.md)
- [GMap.NET keep-or-replace table](Documentation/Audit/KeepOrReplace.md)
- [Risk register](Documentation/Audit/RiskRegister.md)
- [Design decisions](Documentation/Decisions)
- [What works where](Documentation/SupportMatrix.md)
- [Provider compliance](Documentation/Compliance/ProviderCompliance.md)
- [Release checklist](Documentation/Releases/ReleaseChecklist.md)
- [Performance measurements](Documentation/Performance/Measurements.md)
- [Changelog](CHANGELOG.md)

## Licence

MIT. See [LICENSE](LICENSE). The map maths is adapted from GMap.NET, and `TerraMap.Blazor` includes MapLibre GL JS. See [THIRD-PARTY-NOTICES](THIRD-PARTY-NOTICES).
