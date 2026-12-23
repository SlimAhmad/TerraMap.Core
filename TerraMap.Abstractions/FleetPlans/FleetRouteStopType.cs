// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Abstractions.FleetPlans
{
    /// <summary>
    /// Defines why a vehicle stops.
    /// </summary>
    public enum FleetRouteStopType
    {
        /// <summary>
        /// The vehicle starts its route.
        /// </summary>
        Start,

        /// <summary>
        /// The vehicle picks up the load of a job.
        /// </summary>
        Pickup,

        /// <summary>
        /// The vehicle delivers the load of a job.
        /// </summary>
        Delivery,

        /// <summary>
        /// The vehicle ends its route.
        /// </summary>
        End,

        /// <summary>
        /// The driver takes a break.
        /// </summary>
        Break
    }
}
