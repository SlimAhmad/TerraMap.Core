// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;
using Aspire.Hosting.Testing;

namespace TerraMap.Tests.Integration.Brokers
{
    /// <summary>
    /// Runs OSRM, Valhalla, VROOM and Nominatim with a made-up town in containers for all tests of the
    /// collection.
    /// </summary>
    public sealed class MapServerBroker : IAsyncLifetime
    {
        private static readonly TimeSpan startTimeout = TimeSpan.FromMinutes(8);
        private readonly DirectoryInfo osmFolder = Directory.CreateTempSubdirectory("terramap-osm-");
        private DistributedApplication application;

        public string OsrmUrl => GetUrl("osrm");
        public string ValhallaUrl => GetUrl("valhalla");
        public string VroomUrl => GetUrl("vroom");
        public string NominatimUrl => GetUrl("nominatim");

        public async ValueTask InitializeAsync()
        {
            OsmFileBroker.CreateOsmFile(Path.Combine(this.osmFolder.FullName, "town.osm.pbf"));
            LetContainersReadFile();
            using var tokenSource = new CancellationTokenSource(startTimeout);

            IDistributedApplicationTestingBuilder builder =
                await DistributedApplicationTestingBuilder.CreateAsync<Projects.TerraMap_Tests_Integration_AppHost>(
                    [$"--OsmDataPath={this.osmFolder.FullName}"],
                    tokenSource.Token);

            this.application = await builder.BuildAsync(tokenSource.Token);
            await this.application.StartAsync(tokenSource.Token);

            foreach (string resourceName in new[] { "osrm", "valhalla", "vroom", "nominatim" })
            {
                await this.application.ResourceNotifications.WaitForResourceHealthyAsync(
                    resourceName,
                    tokenSource.Token);
            }
        }

        public async ValueTask DisposeAsync()
        {
            if (this.application is not null)
            {
                await this.application.DisposeAsync();
            }

            this.osmFolder.Delete(recursive: true);
        }

        private string GetUrl(string resourceName) =>
            this.application.GetEndpoint(resourceName, endpointName: "http").AbsoluteUri;

        private void LetContainersReadFile()
        {
            if (!OperatingSystem.IsWindows())
            {
                this.osmFolder.UnixFileMode |= UnixFileMode.OtherRead | UnixFileMode.OtherExecute;
            }
        }
    }
}
