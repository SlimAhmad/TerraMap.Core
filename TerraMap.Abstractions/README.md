# TerraMap.Abstractions

The contracts between the TerraMap engine and its providers and renderers.

Reference it to write your own provider or renderer: implement `ITileProvider`, `IRouteProvider`, `IMapRenderer` or one of the other interfaces. Apps get it through `TerraMap.Core`.

TerraMap is a .NET mapping engine that works with any map provider. Read the [documentation](https://github.com/SlimAhmad/TerraMap.Core#readme) and the [notices of the code that it includes](https://github.com/SlimAhmad/TerraMap.Core/blob/main/THIRD-PARTY-NOTICES).
