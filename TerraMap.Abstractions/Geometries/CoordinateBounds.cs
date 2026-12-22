// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Abstractions.Geometries
{
    /// <summary>
    /// Represents a rectangular area in degrees. When <see cref="West"/> is greater than
    /// <see cref="East"/>, the area crosses the 180th meridian.
    /// </summary>
    public class CoordinateBounds
    {
        /// <summary>
        /// Gets or sets the southern latitude in degrees.
        /// </summary>
        public double South { get; set; }

        /// <summary>
        /// Gets or sets the western longitude in degrees.
        /// </summary>
        public double West { get; set; }

        /// <summary>
        /// Gets or sets the northern latitude in degrees.
        /// </summary>
        public double North { get; set; }

        /// <summary>
        /// Gets or sets the eastern longitude in degrees.
        /// </summary>
        public double East { get; set; }
    }
}
