// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Aspire.Hosting;

namespace TerraMap.Tests.Integration.AppHost
{
    public class Program
    {
        public static void Main(string[] arguments)
        {
            IDistributedApplicationBuilder builder = DistributedApplication.CreateBuilder(arguments);

            builder.AddContainer(name: "tileserver", image: "maptiler/tileserver-gl-light", tag: "v5.8.0")
                .WithBindMount(source: builder.Configuration["TileDataPath"], target: "/data", isReadOnly: true)
                .WithArgs("--file", "/data/tiles.mbtiles")
                .WithHttpEndpoint(targetPort: 8080, name: "http")
                .WithHttpHealthCheck("/health");

            builder.Build().Run();
        }
    }
}
