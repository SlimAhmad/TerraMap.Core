// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Android.Content;
using Microsoft.Maui.Storage;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Configurations;
using TerraMap.Providers.OpenStreetMap;
using TerraMap.Providers.OpenStreetMap.Models.Configurations;
using TerraMap.Rendering.Mapbox.Android;
using TerraMap.Rendering.Mapbox.Models.Renderers;
using TerraMap.Rendering.Raster;
using TerraMap.Rendering.Raster.Models.Renderers;

namespace TerraMap.Samples.Maui.Brokers.Maps
{
    /// <summary>
    /// Creates the renderer of the sample: Mapbox if the app was built with an access token, and
    /// OpenStreetMap tiles otherwise.
    /// </summary>
    public class MapBroker
    {
        private const string StreetSourceId = "streets";
        private const string TopographicSourceId = "topographic";

        private static readonly string mapboxAccessToken =
            typeof(MapBroker).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
                .Single(attribute => attribute.Key == "MapboxAccessToken").Value;

        private readonly ITerraMapClient terraMapClient;
        private readonly TerraMapClient topographicTerraMapClient;

        public MapBroker(ITerraMapClient terraMapClient)
        {
            this.terraMapClient = terraMapClient;
            this.topographicTerraMapClient = CreateTopographicTerraMapClient();
        }

        /// <summary>
        /// Gets the tiles to show, or null because the Mapbox style has its own.
        /// </summary>
        public string MapSourceId =>
            string.IsNullOrEmpty(mapboxAccessToken) ? StreetSourceId : null;

        public IMapRenderer CreateMapRenderer(Context context)
        {
            return MapSourceId is null
                ? CreateMapboxMapRenderer(context)
                : CreateRasterMapRenderer();
        }

        private static AndroidMapboxMapRenderer CreateMapboxMapRenderer(Context context)
        {
            var mapboxMapRendererConfiguration = new MapboxMapRendererConfiguration();
            mapboxMapRendererConfiguration.AccessToken = mapboxAccessToken;

            return new AndroidMapboxMapRenderer(mapboxMapRendererConfiguration, context);
        }

        private RasterMapRenderer CreateRasterMapRenderer()
        {
            var rasterMapRendererConfiguration = new RasterMapRendererConfiguration();
            rasterMapRendererConfiguration.MapStyles = CreateTileStyles();
            rasterMapRendererConfiguration.TerraMapClients[StreetSourceId] = this.terraMapClient;
            rasterMapRendererConfiguration.TerraMapClients[TopographicSourceId] = this.topographicTerraMapClient;

            return new RasterMapRenderer(rasterMapRendererConfiguration);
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

        private static TerraMapClient CreateTopographicTerraMapClient()
        {
            var openStreetMapConfiguration = new OpenStreetMapConfiguration
            {
                Name = "OpenTopoMap",
                TileUrlTemplate = "https://tile.opentopomap.org/{z}/{x}/{y}.png",
                UserAgent = "TerraMapSample/0.1 (+https://github.com/SlimAhmad/TerraMap.Core)",
                MaximumZoom = 17,
                Attribution = "© OpenStreetMap contributors, © OpenTopoMap.org (CC-BY-SA)"
            };

            return new TerraMapClient(new TerraMapConfiguration
            {
                TileProvider = new OpenStreetMapTileProvider(openStreetMapConfiguration),
                TileStorageFilePath = Path.Combine(FileSystem.CacheDirectory, "tiles.db")
            });
        }
    }
}
