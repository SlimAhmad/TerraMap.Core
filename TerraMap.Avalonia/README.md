# TerraMap.Avalonia

A map control for Avalonia 12.

Add a renderer too: `TerraMap.Rendering.Raster` for raster tiles, or `TerraMap.Rendering.MapLibre` for vector tiles, bearing and pitch.

```xml
<components:MapComponent x:Name="Map" />
```

Put a `PopupComponent` inside `MapComponent` to show a popup, or a `PinComponent` to let the user choose a place on the map.

Tested on Linux only.

TerraMap is a .NET mapping engine that works with any map provider. Read the [documentation](https://github.com/SlimAhmad/TerraMap.Core#readme) and the [notices of the code that it includes](https://github.com/SlimAhmad/TerraMap.Core/blob/main/THIRD-PARTY-NOTICES).
