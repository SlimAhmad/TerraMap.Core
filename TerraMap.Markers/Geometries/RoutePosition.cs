// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


namespace TerraMap.Markers.Geometries
{
    /// <summary>
    /// Represents the point of a route that is nearest to a place.
    /// </summary>
    internal class RoutePosition
    {
        /// <summary>
        /// Gets or sets the length of the route up to this point.
        /// </summary>
        public double DistanceInMeters { get; set; }

        /// <summary>
        /// Gets or sets how far the place is from the route.
        /// </summary>
        public double DeviationInMeters { get; set; }
    }
}
