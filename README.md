# TerraMap

TerraMap is a .NET mapping engine that doesn't depend on any one map provider. It's built for fleet, logistics and GIS apps on Avalonia, .NET MAUI and Blazor, and it follows [The Standard](https://github.com/hassanhabib/The-Standard).

**Status:** phase 2. TerraMap draws raster maps in Avalonia apps, with markers, lines and polygons, and it caches tiles in memory and on disk. Vector maps with MapLibre come next. Nothing is published on NuGet yet.

## Show a map in Avalonia

Reference `TerraMap.Avalonia` and `TerraMap.Providers.OpenStreetMap`, then create a tile client and a renderer:

```csharp
var terraMapClient = new TerraMapClient(new TerraMapConfiguration
{
    TileProvider = new OpenStreetMapTileProvider(new OpenStreetMapConfiguration
    {
        UserAgent = "MyApp/1.0"
    }),
    TileStorageFilePath = "tiles.db"
});

var rasterMapRendererConfiguration = new RasterMapRendererConfiguration();
rasterMapRendererConfiguration.TerraMapClients["streets"] = terraMapClient;
var rasterMapRenderer = new RasterMapRenderer(rasterMapRendererConfiguration);
```

Give the renderer to a `MapBase` control, and add the source and a layer when the control raises `Ready`:

```csharp
await rasterMapRenderer.AddOrUpdateSourceAsync(
    new MapSource { Id = "streets", Type = MapSourceType.RasterTiles });

await rasterMapRenderer.AddOrUpdateLayerAsync(new MapLayer
{
    Id = "streets",
    SourceId = "streets",
    Type = MapLayerType.Raster,
    IsVisible = true,
    MaximumZoom = 22
});
```

- Put a `MapAttributionBase` over a corner of the map. OpenStreetMap requires its credit to be visible.
- The public OpenStreetMap servers are for light use and don't allow bulk downloads. Read their [tile usage policy](https://operations.osmfoundation.org/policies/tiles/), or set `TileUrlTemplate` to your own server.
- The raster renderer doesn't support bearing, pitch, clustering, vector tiles or camera animations. It throws `RasterMapRendererValidationException` if you ask for them.
- The app owns the renderer and the clients, and disposes the renderer first.

[TerraMap.Samples.Avalonia](TerraMap.Samples.Avalonia) is a complete app:

```bash
dotnet run --project TerraMap.Samples.Avalonia
```

Set `TERRAMAP_TILE_URL` to use another tile server, for example `http://localhost:8080/data/tiles/{z}/{x}/{y}.png`.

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

## Build and test

You need the .NET 11 SDK. The integration tests also need Docker, because .NET Aspire starts a tile server in a container.

```bash
dotnet build
dotnet test
```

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

The logging, date-time and geometry brokers are support brokers and don't count.

## Documentation

- [Repository audit](Documentation/Audit/RepositoryAudit.md)
- [GMap.NET keep-or-replace table](Documentation/Audit/KeepOrReplace.md)
- [Risk register](Documentation/Audit/RiskRegister.md)
- [Design decisions](Documentation/Decisions)

## Licence

MIT. See [LICENSE](LICENSE). The map maths is adapted from GMap.NET, see [THIRD-PARTY-NOTICES](THIRD-PARTY-NOTICES).
