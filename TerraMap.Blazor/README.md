# TerraMap.Blazor

A map component for Blazor that draws with MapLibre GL JS or Mapbox GL JS.

```razor
<div style="height: 400px">
    <MapComponent TerraMapClient="TerraMapClient" />
</div>
```

Set up the client in `Program.cs`, and inject `ITerraMapClient` into the page:

```csharp
using TerraMap.Setups;
using TerraMap.Views;

builder.Services.AddTerraMap(terraMapConfiguration => terraMapConfiguration
    .UseOpenStreetMap("MyApp/1.0"));
```

The component draws with MapLibre. Set `Renderer` to use Mapbox or your own settings.

Put a `PopupComponent` inside `MapComponent` to show a popup that follows a marker, or a `PinComponent` to let the user choose a place on the map.

`SetStyleAsync` of the renderer changes the map style while the map is shown. With Mapbox, `SetStyleOptionsAsync` changes the light of the Standard styles and shows detailed buildings and lanes.

MapLibre GL JS is part of this package. Mapbox GL JS isn't, because its licence doesn't allow that: the browser downloads it from Mapbox, and you need a Mapbox account. Tested with Blazor Server only.

TerraMap is a .NET mapping engine that works with any map provider. Read the [documentation](https://github.com/SlimAhmad/TerraMap.Core#readme) and the [notices of the code that it includes](https://github.com/SlimAhmad/TerraMap.Core/blob/main/THIRD-PARTY-NOTICES).
