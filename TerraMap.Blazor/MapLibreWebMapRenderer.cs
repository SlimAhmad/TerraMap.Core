// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Microsoft.JSInterop;
using TerraMap.Blazor.Models.Brokers.WebMaps;
using TerraMap.Blazor.Models.Renderers;

namespace TerraMap.Blazor
{
    /// <summary>
    /// Draws vector tiles, raster tiles and features in the browser with MapLibre GL JS.
    /// </summary>
    public sealed class MapLibreWebMapRenderer : WebMapRenderer
    {
        private const string BridgePath = "./_content/TerraMap.Blazor/maplibre-bridge.js";

        /// <summary>
        /// Creates a renderer for one map.
        /// </summary>
        /// <param name="mapLibreWebMapRendererConfiguration">The style and the tile clients to use.</param>
        /// <param name="jsRuntime">The JavaScript runtime that Blazor injects into the page.</param>
        /// <exception cref="ArgumentNullException">Thrown when a parameter is null.</exception>
        public MapLibreWebMapRenderer(
            MapLibreWebMapRendererConfiguration mapLibreWebMapRendererConfiguration,
            IJSRuntime jsRuntime)
            : base(
                CreateWebMapConfiguration(mapLibreWebMapRendererConfiguration),
                mapLibreWebMapRendererConfiguration.LoggerFactory,
                jsRuntime)
        { }

        /// <inheritdoc />
        public override string Name => "MapLibre GL JS";

        private static WebMapConfiguration CreateWebMapConfiguration(
            MapLibreWebMapRendererConfiguration mapLibreWebMapRendererConfiguration)
        {
            ArgumentNullException.ThrowIfNull(mapLibreWebMapRendererConfiguration);

            return new WebMapConfiguration
            {
                BridgePath = BridgePath,
                StyleUrl = mapLibreWebMapRendererConfiguration.StyleUrl,
                StyleJson = mapLibreWebMapRendererConfiguration.StyleJson,
                MapStyles = mapLibreWebMapRendererConfiguration.MapStyles,
                TerraMapClients = mapLibreWebMapRendererConfiguration.TerraMapClients
            };
        }
    }
}
