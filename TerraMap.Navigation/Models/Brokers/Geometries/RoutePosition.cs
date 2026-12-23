// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Geometries;

namespace TerraMap.Navigation.Models.Brokers.Geometries
{
    /// <summary>
    /// Represents the point of a route that is nearest to a traveller.
    /// </summary>
    internal class RoutePosition
    {
        public Coordinate Coordinate { get; set; }
        public double DistanceFromStartInMeters { get; set; }
        public double DistanceFromRouteInMeters { get; set; }
    }
}
