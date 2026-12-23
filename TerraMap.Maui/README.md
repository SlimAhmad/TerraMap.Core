# TerraMap.Maui

A map control for .NET MAUI.

```csharp
builder.UseMauiApp<App>().UseTerraMap(terraMapConfiguration);
```

Then put a `MapComponent` on a page. Put a `PopupComponent` inside `MapComponent` to show a popup, or a `PinComponent` to let the user choose a place on the map. It builds for Android, but hasn't run on a device yet. Windows, iOS and Mac Catalyst haven't been tried.

TerraMap is a .NET mapping engine that works with any map provider. Read the [documentation](https://github.com/SlimAhmad/TerraMap.Core#readme) and the [notices of the code that it includes](https://github.com/SlimAhmad/TerraMap.Core/blob/main/THIRD-PARTY-NOTICES).
