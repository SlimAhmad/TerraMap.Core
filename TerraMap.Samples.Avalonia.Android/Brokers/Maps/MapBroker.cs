// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.IO;
using System.Linq;
using System.Reflection;
using Android.App;
using TerraMap.Abstractions.Renderers;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Configurations;
using TerraMap.Providers.OpenStreetMap;
using TerraMap.Providers.OpenStreetMap.Models.Configurations;
using TerraMap.Rendering.Mapbox.Android;
using TerraMap.Rendering.Mapbox.Models.Renderers;
using TerraMap.Rendering.Raster;
using TerraMap.Rendering.Raster.Models.Renderers;
using TerraMap.Views;
using TerraMap.Views.Services.Views.MapViews;

namespace TerraMap.Samples.Avalonia.Android.Brokers.Maps
{
    /// <summary>
    /// Creates the renderer of the sample: Mapbox if the app was built with an access token, and
    /// OpenStreetMap tiles otherwise.
    /// </summary>
    public class MapBroker
    {
        private const string StreetSourceId = "streets";

        private static readonly string mapboxAccessToken =
            typeof(MapBroker).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
                .Single(attribute => attribute.Key == "MapboxAccessToken").Value;

        private readonly TerraMapClient terraMapClient;

        public MapBroker()
        {
            var openStreetMapConfiguration = new OpenStreetMapConfiguration();

            openStreetMapConfiguration.UserAgent =
                "TerraMapSample/0.1 (+https://github.com/SlimAhmad/TerraMap.Core)";

            this.terraMapClient = new TerraMapClient(new TerraMapConfiguration
            {
                TileProvider = new OpenStreetMapTileProvider(openStreetMapConfiguration),
                TileStorageFilePath = Path.Combine(Application.Context.CacheDir.AbsolutePath, "tiles.db")
            });
        }

        /// <summary>
        /// Gets the tiles to show, or null because the Mapbox style has its own.
        /// </summary>
        public string MapSourceId =>
            string.IsNullOrEmpty(mapboxAccessToken) ? StreetSourceId : null;

        public IMapViewService CreateMapViewService() =>
            this.terraMapClient.CreateMapViewService();

        public IMapRenderer CreateMapRenderer()
        {
            return MapSourceId is null
                ? CreateMapboxMapRenderer()
                : CreateRasterMapRenderer();
        }

        private static AndroidMapboxMapRenderer CreateMapboxMapRenderer()
        {
            var mapboxMapRendererConfiguration = new MapboxMapRendererConfiguration();
            mapboxMapRendererConfiguration.AccessToken = mapboxAccessToken;

            return new AndroidMapboxMapRenderer(mapboxMapRendererConfiguration, Application.Context);
        }

        private RasterMapRenderer CreateRasterMapRenderer()
        {
            var rasterMapRendererConfiguration = new RasterMapRendererConfiguration();
            rasterMapRendererConfiguration.TerraMapClients[StreetSourceId] = this.terraMapClient;

            return new RasterMapRenderer(rasterMapRendererConfiguration);
        }
    }
}
