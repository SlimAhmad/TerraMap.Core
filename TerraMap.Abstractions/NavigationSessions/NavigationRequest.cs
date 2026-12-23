// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Routes;

namespace TerraMap.Abstractions.NavigationSessions
{
    /// <summary>
    /// Represents what to navigate to.
    /// </summary>
    public class NavigationRequest
    {
        /// <summary>
        /// Gets or sets the coordinates to visit from the current location, in order. The last one is
        /// the destination.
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
        /// Gets or sets the language of the instructions, for example "en", or null for the
        /// provider's default.
        /// </summary>
        public string Language { get; set; }

        /// <summary>
        /// Gets or sets the route to follow, or null to let the provider choose one.
        /// </summary>
        public Route Route { get; set; }
    }
}
