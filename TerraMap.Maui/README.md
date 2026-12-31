# TerraMap.Maui

A map control for .NET MAUI.

```csharp
using TerraMap.Setups;

builder.UseMauiApp<App>().UseTerraMap(terraMapConfiguration => terraMapConfiguration
    .UseOpenStreetMap("MyApp/1.0"));
```

Then put a `MapComponent` on a page, and set its `TerraMapClient` to the `ITerraMapClient` that the page gets in its constructor. For a Mapbox map on Android, add `TerraMap.Providers.Mapbox` and call `UseTerraMapAndroid()` on the app builder.

 Put a `PopupComponent` inside `MapComponent` to show a popup, or a `PinComponent` to let the user choose a place on the map. It runs on an Android emulator, but hasn't been tried on a phone yet. Windows, iOS and Mac Catalyst haven't been tried.

TerraMap is a .NET mapping engine that works with any map provider. Read the [documentation](https://github.com/SlimAhmad/TerraMap.Core#readme) and the [notices of the code that it includes](https://github.com/SlimAhmad/TerraMap.Core/blob/main/THIRD-PARTY-NOTICES).
