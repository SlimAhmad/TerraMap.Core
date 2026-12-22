// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Abstractions.Layers
{
    /// <summary>
    /// Represents how nearby points are grouped.
    /// </summary>
    public class ClusterOptions
    {
        /// <summary>
        /// Gets or sets how close points must be to join one group.
        /// </summary>
        public double RadiusInPixels { get; set; }

        /// <summary>
        /// Gets or sets the highest zoom level that still groups points.
        /// </summary>
        public double MaximumZoom { get; set; }
    }
}
