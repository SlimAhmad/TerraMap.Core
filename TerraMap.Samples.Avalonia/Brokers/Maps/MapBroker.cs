// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Configurations;
using TerraMap.Providers.OpenStreetMap;
using TerraMap.Providers.OpenStreetMap.Models.Configurations;
using TerraMap.Rendering.Raster;
using TerraMap.Rendering.Raster.Models.Renderers;

namespace TerraMap.Samples.Avalonia.Brokers.Maps
{
    /// <summary>
    /// Creates the two tile sources and the renderer of the sample.
    /// </summary>
    public sealed class MapBroker : IAsyncDisposable
    {
        public const string StreetSourceId = "streets";
        public const string TopographicSourceId = "topographic";
        private readonly List<TerraMapClient> terraMapClients = new List<TerraMapClient>();
        private readonly List<CountingTileProvider> tileProviders = new List<CountingTileProvider>();

        public MapBroker()
        {
            var rasterMapRendererConfiguration = new RasterMapRendererConfiguration();

            rasterMapRendererConfiguration.TerraMapClients[StreetSourceId] =
                CreateTerraMapClient(new OpenStreetMapConfiguration());

            rasterMapRendererConfiguration.TerraMapClients[TopographicSourceId] =
                CreateTerraMapClient(new OpenStreetMapConfiguration
                {
                    Name = "OpenTopoMap",
                    TileUrlTemplate = "https://tile.opentopomap.org/{z}/{x}/{y}.png",
                    MaximumZoom = 17,
                    Attribution = "© OpenStreetMap contributors, © OpenTopoMap.org (CC-BY-SA)"
                });

            Renderer = new RasterMapRenderer(rasterMapRendererConfiguration);
        }

        public event EventHandler TileRequested;

        public RasterMapRenderer Renderer { get; }

        public int GetTileRequestCount()
        {
            int requestCount = 0;

            foreach (CountingTileProvider tileProvider in this.tileProviders)
            {
                requestCount += tileProvider.RequestCount;
            }

            return requestCount;
        }

        public async ValueTask DisposeAsync()
        {
            await Renderer.DisposeAsync();

            foreach (TerraMapClient terraMapClient in this.terraMapClients)
            {
                await terraMapClient.DisposeAsync();
            }
        }

        private TerraMapClient CreateTerraMapClient(OpenStreetMapConfiguration openStreetMapConfiguration)
        {
            string localTileUrlTemplate = Environment.GetEnvironmentVariable("TERRAMAP_TILE_URL");
            openStreetMapConfiguration.UserAgent = "TerraMapSample/0.1 (+https://github.com/SlimAhmad/TerraMap.Core)";

            if (string.IsNullOrWhiteSpace(localTileUrlTemplate) is false)
            {
                openStreetMapConfiguration.TileUrlTemplate = localTileUrlTemplate;
            }

            var tileProvider = new CountingTileProvider(new OpenStreetMapTileProvider(openStreetMapConfiguration));
            tileProvider.Requested += (_, eventArgs) => TileRequested?.Invoke(this, eventArgs);

            var terraMapClient = new TerraMapClient(new TerraMapConfiguration
            {
                TileProvider = tileProvider,
                TileStorageFilePath = GetTileStorageFilePath()
            });

            this.tileProviders.Add(tileProvider);
            this.terraMapClients.Add(terraMapClient);

            return terraMapClient;
        }

        private static string GetTileStorageFilePath()
        {
            string folderPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "TerraMap.Samples");

            Directory.CreateDirectory(folderPath);

            return Path.Combine(folderPath, "tiles.db");
        }
    }
}
