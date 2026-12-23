// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;

namespace TerraMap.Abstractions.Routes
{
    /// <summary>
    /// Describes what a route provider can do.
    /// </summary>
    public class RouteCapabilities
    {
        /// <summary>
        /// Gets or sets the ways to travel that the provider supports.
        /// </summary>
        public List<RouteProfile> Profiles { get; set; }

        /// <summary>
        /// Gets or sets how many waypoints one request may have.
        /// </summary>
        public int MaximumWaypointCount { get; set; }

        /// <summary>
        /// Gets or sets whether the provider can return more than one route.
        /// </summary>
        public bool IsAlternativesSupported { get; set; }

        /// <summary>
        /// Gets or sets the credit that must be visible with the routes, or null.
        /// </summary>
        public string Attribution { get; set; }
    }
}
