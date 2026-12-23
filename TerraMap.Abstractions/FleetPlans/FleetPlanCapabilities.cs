// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using TerraMap.Abstractions.Routes;

namespace TerraMap.Abstractions.FleetPlans
{
    /// <summary>
    /// Describes what a fleet plan provider can do.
    /// </summary>
    public class FleetPlanCapabilities
    {
        /// <summary>
        /// Gets or sets the ways to travel that the provider supports.
        /// </summary>
        public List<RouteProfile> Profiles { get; set; }

        /// <summary>
        /// Gets or sets how many vehicles one request may have.
        /// </summary>
        public int MaximumVehicleCount { get; set; }

        /// <summary>
        /// Gets or sets how many jobs one request may have.
        /// </summary>
        public int MaximumJobCount { get; set; }

        /// <summary>
        /// Gets or sets whether the provider plans the breaks of drivers.
        /// </summary>
        public bool IsBreaksSupported { get; set; }

        /// <summary>
        /// Gets or sets whether the provider can use the travel times in
        /// <see cref="FleetPlanRequest.RouteMatrices"/>. Vehicles with limits need that.
        /// </summary>
        public bool IsRouteMatricesSupported { get; set; }

        /// <summary>
        /// Gets or sets the credit that must be visible with the results, or null.
        /// </summary>
        public string Attribution { get; set; }
    }
}
