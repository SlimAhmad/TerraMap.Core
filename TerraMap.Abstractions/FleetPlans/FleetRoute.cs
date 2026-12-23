// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using TerraMap.Abstractions.Geometries;

namespace TerraMap.Abstractions.FleetPlans
{
    /// <summary>
    /// Represents what one vehicle does.
    /// </summary>
    public class FleetRoute
    {
        /// <summary>
        /// Gets or sets the name of the vehicle.
        /// </summary>
        public string VehicleId { get; set; }

        /// <summary>
        /// Gets or sets where the vehicle stops, in order, with its start and its end if it has them.
        /// </summary>
        public List<FleetRouteStop> Stops { get; set; }

        /// <summary>
        /// Gets or sets the line of the whole route.
        /// </summary>
        public LineString Path { get; set; }

        /// <summary>
        /// Gets or sets the length of the route in meters.
        /// </summary>
        public double DistanceInMeters { get; set; }

        /// <summary>
        /// Gets or sets how long the vehicle travels, without stops and waiting.
        /// </summary>
        public TimeSpan Duration { get; set; }

        /// <summary>
        /// Gets or sets how long the vehicle waits for time windows to open.
        /// </summary>
        public TimeSpan WaitingDuration { get; set; }
    }
}
