// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;

namespace TerraMap.Abstractions.FleetPlans
{
    /// <summary>
    /// Represents which vehicle does which jobs, and in what order.
    /// </summary>
    public class FleetPlan
    {
        /// <summary>
        /// Gets or sets the routes of the vehicles that have jobs.
        /// </summary>
        public List<FleetRoute> Routes { get; set; }

        /// <summary>
        /// Gets or sets the names of the jobs that no vehicle can do in time.
        /// </summary>
        public List<string> UnassignedJobIds { get; set; }
    }
}
