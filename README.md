# TerraMap

TerraMap is a .NET mapping engine that doesn't depend on any one map provider. It's built for fleet, logistics and GIS apps on Avalonia, .NET MAUI and Blazor, and it follows [The Standard](https://github.com/hassanhabib/The-Standard).

**Status:** phase 0. The solution, CI, audit and design decisions are in place. There is no usable map yet.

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

MIT. See [LICENSE](LICENSE).
