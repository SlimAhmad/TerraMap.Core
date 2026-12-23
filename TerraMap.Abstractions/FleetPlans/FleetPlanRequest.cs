// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;

namespace TerraMap.Abstractions.FleetPlans
{
    /// <summary>
    /// Represents what to ask a fleet plan provider for.
    /// </summary>
    public class FleetPlanRequest
    {
        /// <summary>
        /// Gets or sets the vehicles that can do the jobs. At least one is needed.
        /// </summary>
        public List<FleetVehicle> Vehicles { get; set; }

        /// <summary>
        /// Gets or sets the jobs to share out. At least one is needed.
        /// </summary>
        public List<FleetJob> Jobs { get; set; }
    }
}
