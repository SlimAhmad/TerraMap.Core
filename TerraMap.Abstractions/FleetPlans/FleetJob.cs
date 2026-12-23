// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;

namespace TerraMap.Abstractions.FleetPlans
{
    /// <summary>
    /// Represents something to deliver, to pick up, or to bring from one place to another.
    /// </summary>
    public class FleetJob
    {
        /// <summary>
        /// Gets or sets the name of the job in the plan. It must be different from the other jobs.
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets where to pick the load up, or null if vehicles have it on board when they start.
        /// </summary>
        public FleetStop Pickup { get; set; }

        /// <summary>
        /// Gets or sets where to deliver the load, or null if vehicles bring it to their end. A job needs a
        /// pickup or a delivery. If it has both, the same vehicle does both.
        /// </summary>
        public FleetStop Delivery { get; set; }

        /// <summary>
        /// Gets or sets how much the job weighs on a vehicle, in the same measures as
        /// <see cref="FleetVehicle.Capacities"/>, or null for nothing.
        /// </summary>
        public List<int> Amounts { get; set; }

        /// <summary>
        /// Gets or sets what a vehicle must be able to do for this job, or null for nothing special.
        /// </summary>
        public List<string> Skills { get; set; }

        /// <summary>
        /// Gets or sets how important the job is, from 0 to 100, if there isn't enough time or space for all.
        /// </summary>
        public int Priority { get; set; }
    }
}
