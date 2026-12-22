# GMap.NET: keep or replace

Based on GMap.NET commit `392d163f482159232020b8338835d4889fc73f16`. See [RepositoryAudit.md](RepositoryAudit.md) for the findings behind each row.

- **Import**: bring the code over on an `IMPORT` branch, keep its notice, reshape it and add tests.
- **Rebuild**: write it again the Standard way. The GMap.NET code is only a reference.
- **Drop**: not used.

| GMap.NET part | Verdict | Where it goes in TerraMap | Notes |
| --- | --- | --- | --- |
| `Projections/MercatorProjection`, tile maths in `PureProjection` | Import | `GeometryBroker` | Use `double` pixels and 64-bit tile counts, clamp to the tile matrix, drop the lookup caches |
| Distance and bearing in `PureProjection` | Import | `GeometryBroker` | Return metres, not kilometres |
| Polyline codec | Import | `GeometryBroker` | Add precision 6 and reject truncated input |
| `Projections/PlateCarreeProjection` | Import later | `GeometryBroker` | Only when a provider needs EPSG:4326 tiles |
| `PointLatLng`, `RectLatLng`, `GPoint`, `GSize`, `GRect` | Rebuild | Foundation models | Plain models with validated values. No `+` or `Offset` operators and no "empty" flag |
| National projections (Lithuania, Latvia, Sweden, Switzerland, Czechia, Dubai, Yandex, Pergo) | Drop | | Add one only when a user asks for that provider |
| `Gps/gpx.cs` | Rebuild | GPX import and export, phase 6 | The file is generated from the public GPX 1.1 schema, so generate our own |
| `Internals/Core.cs`, `TileMatrix`, `Tile`, `LoadTask` | Rebuild | Raster renderer and `TileOrchestrationService` | Depends on the GPL lock and on static state |
| `CacheProviders/MemoryCache`, `KiberTileCache` | Rebuild | `TileMemoryCacheBroker` | Least recently used, size bound |
| `CacheProviders/SQLitePureImageCache` | Rebuild | `TileStorageBroker` | MBTiles or SQLite through Microsoft.Data.Sqlite, with expiry per source |
| MSSQL, MySQL, PostgreSQL and SQL CE caches | Drop | | |
| `MapProviders/Etc/MBTilesMapProvider` | Rebuild | `TileStorageBroker` | |
| OpenStreetMap, GraphHopper, Stadia, MapTiler, ArcGIS, Azure, HERE, TomTom and Mapbox providers | Rebuild | `TerraMap.Providers.*` | Useful as a reference for request and response shapes. Each needs a terms check first |
| Google, Bing and Yandex tiles | Drop | | Breaks those providers' terms, and the brief rules it out |
| Other regional tile providers (Czech, Lithuanian, Latvian, Spanish, NearMap, WikiMapia, UMP) | Drop | | |
| `MapProviderCapabilities` | Rebuild | `CapabilityService` | Good idea, but it's inferred from implemented interfaces. TerraMap providers declare theirs |
| `GMaps`, `Cache`, `GMapProviders` | Drop | | Static singletons |
| `Internals/Threading/*` | **Never copy** | | `FastResourceLock` is GPL-3.0-or-later |
| `Internals/SocksProxySocket/*`, `Internals/Compression/ZipStorer.cs` | Drop | | .NET has SOCKS support and ZIP built in |
| `TileHttpHost` | Drop | | |
| WinForms, WPF, Avalonia and Blazor controls | Drop | | Avalonia is stuck on 0.10. Marker and gesture behaviour is a reference for phase 2 |

Every imported file keeps GMap.NET's copyright line, and the first import adds its MIT notice to `THIRD-PARTY-NOTICES`.
