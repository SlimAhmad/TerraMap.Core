// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Abstractions.Geometries
{
    /// <summary>
    /// Represents a position in Web Mercator pixels at one zoom level. The origin is the
    /// north-west corner of the world, X grows to the east and Y grows to the south.
    /// </summary>
    public class WorldPoint
    {
        /// <summary>
        /// Gets or sets the horizontal position in pixels.
        /// </summary>
        public double X { get; set; }

        /// <summary>
        /// Gets or sets the vertical position in pixels.
        /// </summary>
        public double Y { get; set; }
    }
}
