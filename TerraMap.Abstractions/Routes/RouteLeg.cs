// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;

namespace TerraMap.Abstractions.Routes
{
    /// <summary>
    /// Represents the part of a route between two waypoints.
    /// </summary>
    public class RouteLeg
    {
        /// <summary>
        /// Gets or sets the length of the leg in meters.
        /// </summary>
        public double DistanceInMeters { get; set; }

        /// <summary>
        /// Gets or sets how long the leg takes.
        /// </summary>
        public TimeSpan Duration { get; set; }

        /// <summary>
        /// Gets or sets the steps of the leg, in order. The last step is the arrival.
        /// </summary>
        public List<RouteStep> Steps { get; set; }
    }
}
