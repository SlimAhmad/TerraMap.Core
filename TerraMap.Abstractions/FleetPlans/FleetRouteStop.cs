// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.Geometries;

namespace TerraMap.Abstractions.FleetPlans
{
    /// <summary>
    /// Represents a stop on the route of a vehicle.
    /// </summary>
    public class FleetRouteStop
    {
        /// <summary>
        /// Gets or sets why the vehicle stops.
        /// </summary>
        public FleetRouteStopType Type { get; set; }

        /// <summary>
        /// Gets or sets the name of the job, or null at a break and at the start and the end of the route.
        /// </summary>
        public string JobId { get; set; }

        /// <summary>
        /// Gets or sets where the vehicle stops, or null at a break, which the driver takes somewhere between
        /// the stops before and after it.
        /// </summary>
        public Coordinate Location { get; set; }

        /// <summary>
        /// Gets or sets when the vehicle arrives.
        /// </summary>
        public DateTimeOffset ArrivesAt { get; set; }

        /// <summary>
        /// Gets or sets how long the vehicle waits before the stop may begin.
        /// </summary>
        public TimeSpan WaitingDuration { get; set; }

        /// <summary>
        /// Gets or sets how long the stop takes.
        /// </summary>
        public TimeSpan ServiceDuration { get; set; }
    }
}
