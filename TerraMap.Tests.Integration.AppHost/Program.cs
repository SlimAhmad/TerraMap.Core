// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Aspire.Hosting;

namespace TerraMap.Tests.Integration.AppHost
{
    public class Program
    {
        private const string DataPath = "/data";
        private const string OsmFileName = "town.osm.pbf";
        private const string EndpointName = "http";

        public static void Main(string[] arguments)
        {
            IDistributedApplicationBuilder builder = DistributedApplication.CreateBuilder(arguments);

            string tileDataPath = builder.Configuration["TileDataPath"];
            string osmDataPath = builder.Configuration["OsmDataPath"];

            if (tileDataPath is not null)
            {
                AddTileServer(builder, tileDataPath);
            }

            if (osmDataPath is not null)
            {
                AddOsrm(builder, osmDataPath);
                AddValhalla(builder, osmDataPath);
                AddNominatim(builder, osmDataPath);
            }

            builder.Build().Run();
        }

        private static void AddTileServer(IDistributedApplicationBuilder builder, string tileDataPath)
        {
            builder.AddContainer(name: "tileserver", image: "maptiler/tileserver-gl-light", tag: "v5.8.0")
                .WithBindMount(source: tileDataPath, target: DataPath, isReadOnly: true)
                .WithArgs("--file", $"{DataPath}/tiles.mbtiles")
                .WithHttpEndpoint(targetPort: 8080, name: EndpointName)
                .WithHttpHealthCheck("/health");
        }

        private static void AddOsrm(IDistributedApplicationBuilder builder, string osmDataPath)
        {
            string command =
                $"cp {DataPath}/{OsmFileName} /tmp/town.osm.pbf " +
                "&& osrm-extract -p /opt/car.lua /tmp/town.osm.pbf " +
                "&& osrm-partition /tmp/town.osrm " +
                "&& osrm-customize /tmp/town.osrm " +
                "&& osrm-routed --algorithm mld /tmp/town.osrm";

            builder.AddContainer(name: "osrm", image: "osrm/osrm-backend", tag: "v5.25.0")
                .WithBindMount(source: osmDataPath, target: DataPath, isReadOnly: true)
                .WithEntrypoint("sh")
                .WithArgs("-c", command)
                .WithHttpEndpoint(targetPort: 5000, name: EndpointName)
                .WithHttpHealthCheck("/nearest/v1/driving/10,10");
        }

        private static void AddValhalla(IDistributedApplicationBuilder builder, string osmDataPath)
        {
            string command =
                "valhalla_build_config --mjolnir-tile-dir /tmp/tiles --mjolnir-tile-extract '' " +
                "--mjolnir-admin '' --mjolnir-timezone '' > /tmp/valhalla.json " +
                $"&& valhalla_build_tiles -c /tmp/valhalla.json {DataPath}/{OsmFileName} " +
                "&& valhalla_service /tmp/valhalla.json 1";

            builder.AddContainer(name: "valhalla", image: "valhalla/valhalla", tag: "run-3.3.0")
                .WithBindMount(source: osmDataPath, target: DataPath, isReadOnly: true)
                .WithEntrypoint("sh")
                .WithArgs("-c", command)
                .WithHttpEndpoint(targetPort: 8002, name: EndpointName)
                .WithHttpHealthCheck("/status");
        }

        private static void AddNominatim(IDistributedApplicationBuilder builder, string osmDataPath)
        {
            builder.AddContainer(name: "nominatim", image: "mediagis/nominatim", tag: "5.3.3")
                .WithBindMount(source: osmDataPath, target: DataPath, isReadOnly: true)
                .WithEnvironment("PBF_PATH", $"{DataPath}/{OsmFileName}")
                .WithEnvironment("FREEZE", "true")
                .WithHttpEndpoint(targetPort: 8080, name: EndpointName)
                .WithHttpHealthCheck("/status");
        }
    }
}
