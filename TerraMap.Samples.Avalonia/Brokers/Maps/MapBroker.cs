// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Configurations;
using TerraMap.Providers.OpenStreetMap;
using TerraMap.Providers.OpenStreetMap.Models.Configurations;
using TerraMap.Rendering.MapLibre;
using TerraMap.Rendering.MapLibre.Models.Renderers;
using TerraMap.Rendering.Raster;
using TerraMap.Rendering.Raster.Models.Renderers;
using TerraMap.Rendering.Skia;
using TerraMap.Views;
using TerraMap.Views.Services.Views.MapViews;

namespace TerraMap.Samples.Avalonia.Brokers.Maps
{
    /// <summary>
    /// Creates the two tile sources and the renderers of the sample.
    /// </summary>
    public sealed class MapBroker : IAsyncDisposable
    {
        public const string StreetSourceId = "streets";
        public const string TopographicSourceId = "topographic";
        private const string UserAgent = "TerraMapSample/0.1 (+https://github.com/SlimAhmad/TerraMap.Core)";

        private readonly Dictionary<string, TerraMapClient> terraMapClients =
            new Dictionary<string, TerraMapClient>();

        private readonly List<CountingTileProvider> tileProviders = new List<CountingTileProvider>();

        public MapBroker()
        {
            this.terraMapClients[StreetSourceId] =
                CreateTerraMapClient(new OpenStreetMapConfiguration());

            this.terraMapClients[TopographicSourceId] =
                CreateTerraMapClient(new OpenStreetMapConfiguration
                {
                    Name = "OpenTopoMap",
                    TileUrlTemplate = "https://tile.opentopomap.org/{z}/{x}/{y}.png",
                    MaximumZoom = 17,
                    Attribution = "© OpenStreetMap contributors, © OpenTopoMap.org (CC-BY-SA)"
                });
        }

        public event EventHandler TileRequested;

        /// <summary>
        /// Gets the address of the MapLibre style to show instead of the tiles, or null.
        /// </summary>
        public string StyleUrl { get; } = Environment.GetEnvironmentVariable("TERRAMAP_STYLE_URL");

        public IMapViewService CreateMapViewService(string mapSourceId) =>
            this.terraMapClients[mapSourceId].CreateMapViewService();

        public ICanvasMapRenderer CreateRasterMapRenderer()
        {
            var rasterMapRendererConfiguration = new RasterMapRendererConfiguration();
            rasterMapRendererConfiguration.MapStyles = CreateTileStyles();

            foreach ((string mapSourceId, TerraMapClient terraMapClient) in this.terraMapClients)
            {
                rasterMapRendererConfiguration.TerraMapClients[mapSourceId] = terraMapClient;
            }

            return new RasterMapRenderer(rasterMapRendererConfiguration);
        }

        public ICanvasMapRenderer CreateMapLibreMapRenderer()
        {
            var mapLibreMapRendererConfiguration = new MapLibreMapRendererConfiguration
            {
                StyleUrl = StyleUrl,
                UserAgent = UserAgent,
                MapStyles = [.. CreateOwnStyles(), .. CreateTileStyles(), .. CreateVectorStyles()]
            };

            foreach ((string mapSourceId, TerraMapClient terraMapClient) in this.terraMapClients)
            {
                mapLibreMapRendererConfiguration.TerraMapClients[mapSourceId] = terraMapClient;
            }

            return new MapLibreMapRenderer(mapLibreMapRendererConfiguration);
        }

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
            foreach (TerraMapClient terraMapClient in this.terraMapClients.Values)
            {
                await terraMapClient.DisposeAsync();
            }
        }

        private TerraMapClient CreateTerraMapClient(OpenStreetMapConfiguration openStreetMapConfiguration)
        {
            string localTileUrlTemplate = Environment.GetEnvironmentVariable("TERRAMAP_TILE_URL");
            openStreetMapConfiguration.UserAgent = UserAgent;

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

            return terraMapClient;
        }

        private List<MapStyle> CreateOwnStyles()
        {
            return StyleUrl is null
                ? []
                : [new MapStyle { Id = "own", Name = "Own style", Type = MapStyleType.Custom, StyleUrl = StyleUrl }];
        }

        private static List<MapStyle> CreateTileStyles()
        {
            return
            [
                new MapStyle
                {
                    Id = StreetSourceId,
                    Name = "Streets",
                    Type = MapStyleType.Streets,
                    TileSourceId = StreetSourceId
                },

                new MapStyle
                {
                    Id = TopographicSourceId,
                    Name = "Terrain",
                    Type = MapStyleType.Terrain,
                    TileSourceId = TopographicSourceId
                }
            ];
        }

        // OpenFreeMap shares these styles without a key. The renderer shows the credits they ask for.
        private static List<MapStyle> CreateVectorStyles()
        {
            return
            [
                new MapStyle
                {
                    Id = "light",
                    Name = "Light",
                    Type = MapStyleType.Light,
                    StyleUrl = "https://tiles.openfreemap.org/styles/positron"
                },

                new MapStyle
                {
                    Id = "dark",
                    Name = "Dark",
                    Type = MapStyleType.Dark,
                    StyleUrl = "https://tiles.openfreemap.org/styles/dark"
                }
            ];
        }

        private static string GetTileStorageFilePath()
        {
            string folderPath = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData,
                    Environment.SpecialFolderOption.Create),

                "TerraMap.Samples");

            Directory.CreateDirectory(folderPath);

            return Path.Combine(folderPath, "tiles.db");
        }
    }
}
