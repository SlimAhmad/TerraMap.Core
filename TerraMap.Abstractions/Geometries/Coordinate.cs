// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Abstractions.Geometries
{
    /// <summary>
    /// Represents a WGS 84 position in degrees.
    /// </summary>
    public class Coordinate : IGeometry
    {
        /// <summary>
        /// Gets or sets the latitude in degrees, from -90 to 90.
        /// </summary>
        public double Latitude { get; set; }

        /// <summary>
        /// Gets or sets the longitude in degrees, from -180 to 180.
        /// </summary>
        public double Longitude { get; set; }
    }
}
