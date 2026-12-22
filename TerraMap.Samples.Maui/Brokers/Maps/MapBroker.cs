// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Linq;
using System.Reflection;
using Android.Content;
using TerraMap.Abstractions.Renderers;
using TerraMap.Core.Clients.TerraMaps;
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

        private static readonly string mapboxAccessToken =
            typeof(MapBroker).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
                .Single(attribute => attribute.Key == "MapboxAccessToken").Value;

        private readonly ITerraMapClient terraMapClient;

        public MapBroker(ITerraMapClient terraMapClient) =>
            this.terraMapClient = terraMapClient;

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
            rasterMapRendererConfiguration.TerraMapClients[StreetSourceId] = this.terraMapClient;

            return new RasterMapRenderer(rasterMapRendererConfiguration);
        }
    }
}
