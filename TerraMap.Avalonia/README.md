# TerraMap.Avalonia

A map control for Avalonia 12.

```xml
<components:MapComponent x:Name="Map" />
```

```csharp
using TerraMap.Setups;

var terraMapConfiguration = new TerraMapConfiguration();
terraMapConfiguration.UseOpenStreetMap("MyApp/1.0");
Map.TerraMapClient = new TerraMapClient(terraMapConfiguration);
```

It draws raster tiles. Add `TerraMap.Rendering.MapLibre` for vector tiles, bearing and pitch, or `TerraMap.Providers.Mapbox` for Mapbox.

Put a `PopupComponent` inside `MapComponent` to show a popup, or a `PinComponent` to let the user choose a place on the map.

Tested on Linux and on an Android emulator. For a Mapbox map on Android, call `UseTerraMapAndroid()` on the app builder. The map then lies under what Avalonia draws, so any control can lie over it.

TerraMap is a .NET mapping engine that works with any map provider. Read the [documentation](https://github.com/SlimAhmad/TerraMap.Core#readme) and the [notices of the code that it includes](https://github.com/SlimAhmad/TerraMap.Core/blob/main/THIRD-PARTY-NOTICES).
