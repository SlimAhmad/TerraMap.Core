// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Geometries;

namespace TerraMap.Abstractions.Maps
{
    /// <summary>
    /// Represents where the map is looking.
    /// </summary>
    public class MapCamera
    {
        /// <summary>
        /// Gets or sets the position at the center of the map.
        /// </summary>
        public Coordinate Center { get; set; }

        /// <summary>
        /// Gets or sets the zoom level. Fractions are allowed. At zoom level 0 the whole world is 256
        /// device-independent pixels wide, and every level doubles that width.
        /// </summary>
        public double Zoom { get; set; }

        /// <summary>
        /// Gets or sets the direction at the top of the map, in degrees clockwise from north.
        /// </summary>
        public double Bearing { get; set; }

        /// <summary>
        /// Gets or sets the tilt in degrees, where 0 looks straight down.
        /// </summary>
        public double Pitch { get; set; }
    }
}
