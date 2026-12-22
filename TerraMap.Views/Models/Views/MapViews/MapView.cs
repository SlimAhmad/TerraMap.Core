// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Layers;

namespace TerraMap.Views.Models.Views.MapViews
{
    /// <summary>
    /// Represents the tiles that a map component shows under the layers of the app.
    /// </summary>
    public class MapView
    {
        /// <summary>
        /// Gets or sets the name of the tile provider.
        /// </summary>
        public string ProviderName { get; set; }

        /// <summary>
        /// Gets or sets the source to add to the renderer.
        /// </summary>
        public MapSource Source { get; set; }

        /// <summary>
        /// Gets or sets the layer that draws the source. Its order is 0, so give the layers of the
        /// app a higher order.
        /// </summary>
        public MapLayer Layer { get; set; }
    }
}
