// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using TerraMap.Abstractions.Routes;

namespace TerraMap.Abstractions.RouteMatrices
{
    /// <summary>
    /// Describes what a route matrix provider can do.
    /// </summary>
    public class RouteMatrixCapabilities
    {
        /// <summary>
        /// Gets or sets the ways to travel that the provider supports.
        /// </summary>
        public List<RouteProfile> Profiles { get; set; }

        /// <summary>
        /// Gets or sets how many origins and destinations one request may have together.
        /// </summary>
        public int MaximumCoordinateCount { get; set; }

        /// <summary>
        /// Gets or sets which limits of roads the provider can respect for each way to travel, or null
        /// for none.
        /// </summary>
        public Dictionary<RouteProfile, List<RouteVehicleLimit>> VehicleLimits { get; set; }

        /// <summary>
        /// Gets or sets the credit that must be visible with the results, or null.
        /// </summary>
        public string Attribution { get; set; }
    }
}
