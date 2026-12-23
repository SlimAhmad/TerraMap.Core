// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Geometries;

namespace TerraMap.Abstractions.Geofences
{
    /// <summary>
    /// Represents an area to watch: either a polygon, or a circle with a center and a radius.
    /// </summary>
    public class Geofence
    {
        /// <summary>
        /// Gets or sets what the app knows the geofence by.
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the geofence, or null if it has none.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the outline of the area, or null for a circle.
        /// </summary>
        public Polygon Area { get; set; }

        /// <summary>
        /// Gets or sets the center of the circle, or null for a polygon.
        /// </summary>
        public Coordinate Center { get; set; }

        /// <summary>
        /// Gets or sets the radius of the circle in meters. It applies only to a circle.
        /// </summary>
        public double RadiusInMeters { get; set; }
    }
}
