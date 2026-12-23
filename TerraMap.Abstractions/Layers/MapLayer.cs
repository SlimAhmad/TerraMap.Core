// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;

namespace TerraMap.Abstractions.Layers
{
    /// <summary>
    /// Represents one way of drawing a source.
    /// </summary>
    public class MapLayer
    {
        /// <summary>
        /// Gets or sets the id, unique within the map.
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the id of the source to draw.
        /// </summary>
        public string SourceId { get; set; }

        /// <summary>
        /// Gets or sets the part of the source to draw, for a source of type
        /// <see cref="MapSourceType.VectorTiles"/>. Other sources have only one part, so use null.
        /// </summary>
        public string SourceLayer { get; set; }

        /// <summary>
        /// Gets or sets how the source is drawn.
        /// </summary>
        public MapLayerType Type { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the layer is drawn.
        /// </summary>
        public bool IsVisible { get; set; }

        /// <summary>
        /// Gets or sets the position in the stack. Higher layers are drawn on top.
        /// </summary>
        public int Order { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the layer lies on the ground, so that the buildings,
        /// trees and names of a map that has them in 3D stand in front of it. It suits routes. Other maps
        /// draw the layer like any other. Give the layers on the ground the lowest
        /// <see cref="Order"/>, because they always lie below the rest on a map in 3D.
        /// </summary>
        public bool IsOnGround { get; set; }

        /// <summary>
        /// Gets or sets the lowest zoom level that shows the layer.
        /// </summary>
        public double MinimumZoom { get; set; }

        /// <summary>
        /// Gets or sets the highest zoom level that shows the layer.
        /// </summary>
        public double MaximumZoom { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether features in the layer can be tapped.
        /// </summary>
        public bool IsHitTestable { get; set; }

        /// <summary>
        /// Gets or sets the style values, such as a color or a width.
        /// </summary>
        public Dictionary<string, object> StyleProperties { get; set; }
    }
}
