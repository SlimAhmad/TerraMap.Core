// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using TerraMap.Abstractions.Layers;

namespace TerraMap.Abstractions.Renderers
{
    /// <summary>
    /// Describes what a renderer can draw.
    /// </summary>
    public class RendererCapabilities
    {
        /// <summary>
        /// Gets or sets the source types the renderer can read.
        /// </summary>
        public List<MapSourceType> SourceTypes { get; set; }

        /// <summary>
        /// Gets or sets the layer types the renderer can draw.
        /// </summary>
        public List<MapLayerType> LayerTypes { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the map can be rotated.
        /// </summary>
        public bool IsBearingSupported { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the map can be tilted.
        /// </summary>
        public bool IsPitchSupported { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether nearby points can be grouped.
        /// </summary>
        public bool IsClusteringSupported { get; set; }
    }
}
