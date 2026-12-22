// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Android.Content;
using Android.Views;
using TerraMap.Abstractions.Renderers;
using TerraMap.Rendering.Mapbox.Android.Brokers.Mapboxes;
using TerraMap.Rendering.Mapbox.Models.Renderers;

namespace TerraMap.Rendering.Mapbox.Android
{
    /// <summary>
    /// Draws Mapbox styles, vector tiles, raster tiles and features on Android with the Mapbox Maps SDK.
    /// </summary>
    /// <remarks>
    /// Create the renderer on the main thread, and add <see cref="View"/> to the screen. TerraMap's tiles
    /// use the HTTP interceptor of the Mapbox SDK. The SDK has only one, so an app can't set its own.
    /// </remarks>
    public sealed class AndroidMapboxMapRenderer : MapboxMapRenderer, INativeMapRenderer
    {
        private readonly MapboxBroker mapboxBroker;

        /// <summary>
        /// Creates a renderer for one map.
        /// </summary>
        /// <param name="mapboxMapRendererConfiguration">
        /// The access token, the style and the tile clients to use.
        /// </param>
        /// <param name="context">The activity that shows the map.</param>
        public AndroidMapboxMapRenderer(
            MapboxMapRendererConfiguration mapboxMapRendererConfiguration,
            Context context)
            : this(
                mapboxMapRendererConfiguration,
                new MapboxBroker(mapboxMapRendererConfiguration, context))
        { }

        private AndroidMapboxMapRenderer(
            MapboxMapRendererConfiguration mapboxMapRendererConfiguration,
            MapboxBroker mapboxBroker)
            : base(mapboxMapRendererConfiguration, mapboxBroker) =>
            this.mapboxBroker = mapboxBroker;

        /// <summary>
        /// Gets the view that shows the map.
        /// </summary>
        public View View => this.mapboxBroker.MapView;

        /// <inheritdoc />
        public object NativeView => View;
    }
}
