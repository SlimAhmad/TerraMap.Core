// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;
using Microsoft.Extensions.Configuration;

namespace TerraMap.Samples.Logistics.AppHost
{
    /// <summary>
    /// Starts OSRM and VROOM in Docker, and the page that plans deliveries with them.
    /// </summary>
    public static class Program
    {
        private const string MonacoUrl = "https://download.geofabrik.de/europe/monaco-latest.osm.pbf";
        private const string ProjectPath = "../TerraMap.Samples.Logistics/TerraMap.Samples.Logistics.csproj";
        private const string EndpointName = "http";
        private const string DataPath = "/data";

        public static async Task Main(string[] arguments)
        {
            IDistributedApplicationBuilder builder = DistributedApplication.CreateBuilder(arguments);

            string osmFilePath = builder.Configuration["OsmFilePath"] is string givenFilePath
                ? Path.GetFullPath(givenFilePath)
                : await DownloadMonacoAsync();

            IResourceBuilder<ContainerResource> osrm = AddOsrm(builder, osmFilePath);
            IResourceBuilder<ContainerResource> vroom = AddVroom(builder, osrm);

            builder.AddDotnetProject(name: "deliveries", path: ProjectPath)
                .WithEnvironment("VROOM_URL", vroom.GetEndpoint(EndpointName))
                .WithExternalHttpEndpoints()
                .WaitFor(vroom);

            await builder.Build().RunAsync();
        }

        // The file is kept, so later starts work without the download.
        private static async Task<string> DownloadMonacoAsync()
        {
            string folderPath = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData,
                    Environment.SpecialFolderOption.Create),

                "TerraMap.Samples.Logistics");

            string filePath = Path.Combine(folderPath, "monaco.osm.pbf");

            if (File.Exists(filePath) is false)
            {
                Console.WriteLine($"Downloading the roads of Monaco from {MonacoUrl}");
                Directory.CreateDirectory(folderPath);
                using var httpClient = new HttpClient();
                byte[] content = await httpClient.GetByteArrayAsync(MonacoUrl);
                await File.WriteAllBytesAsync(filePath, content);
            }

            return filePath;
        }

        private static IResourceBuilder<ContainerResource> AddOsrm(
            IDistributedApplicationBuilder builder,
            string osmFilePath)
        {
            // Docker shows an empty folder in place of a file that it can't see.
            string command =
                $"if [ ! -f {DataPath}/roads.osm.pbf ] || [ ! -s {DataPath}/roads.osm.pbf ]; then " +
                "echo \"Docker can't see the road data, or it is empty: $OSM_FILE_PATH. " +
                "Set OsmFilePath to an .osm.pbf file in a folder that is shared with Docker.\" >&2; exit 1; fi; " +
                $"cp {DataPath}/roads.osm.pbf /tmp/roads.osm.pbf " +
                "&& osrm-extract -p /opt/car.lua /tmp/roads.osm.pbf " +
                "&& osrm-partition /tmp/roads.osrm " +
                "&& osrm-customize /tmp/roads.osrm " +
                "&& osrm-routed --algorithm mld /tmp/roads.osrm";

            return builder.AddContainer(name: "osrm", image: "osrm/osrm-backend", tag: "v5.25.0")
                .WithBindMount(source: osmFilePath, target: $"{DataPath}/roads.osm.pbf", isReadOnly: true)
                .WithEnvironment("OSM_FILE_PATH", osmFilePath)
                .WithEntrypoint("sh")
                .WithArgs("-c", command)
                .WithHttpEndpoint(targetPort: 5000, name: EndpointName)
                .WithHttpHealthCheck("/nearest/v1/driving/7.42,43.73");
        }

        private static IResourceBuilder<ContainerResource> AddVroom(
            IDistributedApplicationBuilder builder,
            IResourceBuilder<ContainerResource> osrm)
        {
            // The first host in the image's settings is the OSRM server for cars.
            string command =
                "sed -i \"0,/host: '0.0.0.0'/s//host: 'osrm'/\" /vroom-express/config.yml " +
                "&& exec bash /docker-entrypoint.sh";

            return builder.AddContainer(name: "vroom", image: "vroomvrp/vroom-docker", tag: "v1.13.0")
                .WithEntrypoint("sh")
                .WithArgs("-c", command)
                .WithHttpEndpoint(targetPort: 3000, name: EndpointName)
                .WithHttpHealthCheck("/health")
                .WaitFor(osrm);
        }
    }
}
