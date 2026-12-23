# TerraMap.Core

The TerraMap engine. It fetches, caches and checks map data from any provider, and has no user interface.

```csharp
var terraMapClient = new TerraMapClient(new TerraMapConfiguration
{
    TileProvider = tileProvider,
    RouteProvider = routeProvider,
    TileStorageFilePath = "tiles.db"
});
```

Set only the providers that you need. `CapabilityClient` tells what they can do, and a call that no provider supports throws an exception that says so. Set `LoggerFactory` to see TerraMap's logs.

TerraMap is a .NET mapping engine that works with any map provider. Read the [documentation](https://github.com/SlimAhmad/TerraMap.Core#readme) and the [notices of the code that it includes](https://github.com/SlimAhmad/TerraMap.Core/blob/main/THIRD-PARTY-NOTICES).
