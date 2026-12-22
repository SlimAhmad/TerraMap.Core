# TerraMap

TerraMap is a .NET mapping engine that doesn't depend on any one map provider. It's built for fleet, logistics and GIS apps on Avalonia, .NET MAUI and Blazor, and it follows [The Standard](https://github.com/hassanhabib/The-Standard).

**Status:** phase 1. The engine core has models, map maths, provider and renderer contracts, and clients for tiles and capabilities. It doesn't draw a map yet. That starts in phase 2.

## Use the engine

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

You need the .NET 11 SDK.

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

A unit test checks these rules for every service in `TerraMap.Core`:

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
