// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using TerraMap.Abstractions.Geometries;

namespace TerraMap.Abstractions.Routes
{
    /// <summary>
    /// Represents what to ask a route provider for.
    /// </summary>
    public class RouteRequest
    {
        /// <summary>
        /// Gets or sets the coordinates to visit, in order. A route needs at least two.
        /// </summary>
        public List<Coordinate> Waypoints { get; set; }

        /// <summary>
        /// Gets or sets how to travel.
        /// </summary>
        public RouteProfile Profile { get; set; }

        /// <summary>
        /// Gets or sets the size and the load of the vehicle, or null if they don't matter.
        /// </summary>
        public RouteVehicle Vehicle { get; set; }

        /// <summary>
        /// Gets or sets whether the provider may return more than one route.
        /// </summary>
        public bool IsAlternativesIncluded { get; set; }

        /// <summary>
        /// Gets or sets the language of the instructions, for example "en", or null for the
        /// provider's default.
        /// </summary>
        public string Language { get; set; }
    }
}
