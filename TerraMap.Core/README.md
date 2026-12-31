# TerraMap.Core

The TerraMap engine. It fetches, caches and checks map data from any provider, and has no user interface.

```csharp
using TerraMap.Setups;

var terraMapConfiguration = new TerraMapConfiguration();

terraMapConfiguration.UseOpenStreetMap("MyApp/1.0")
    .UseOsrm("http://localhost:5000")
        .UseNominatim(serverUrl: "http://localhost:8080", userAgent: "MyApp/1.0");

var terraMapClient = new TerraMapClient(terraMapConfiguration);
```

It includes markers, turn-by-turn navigation, and providers for OpenStreetMap tiles, OSRM, Valhalla, VROOM, Nominatim and locations that your app passes in. To show a map, install `TerraMap.Avalonia`, `TerraMap.Maui` or `TerraMap.Blazor`, which bring this package.

Set only the providers that you need. `CapabilityClient` tells what they can do, and a call that no provider supports throws an exception that says so. Set `LoggerFactory` to see TerraMap's logs.

TerraMap is a .NET mapping engine that works with any map provider. Read the [documentation](https://github.com/SlimAhmad/TerraMap.Core#readme) and the [notices of the code that it includes](https://github.com/SlimAhmad/TerraMap.Core/blob/main/THIRD-PARTY-NOTICES).
