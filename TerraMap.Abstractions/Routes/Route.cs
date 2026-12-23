// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using TerraMap.Abstractions.Geometries;

namespace TerraMap.Abstractions.Routes
{
    /// <summary>
    /// Represents a way to travel through the waypoints of a request.
    /// </summary>
    public class Route
    {
        /// <summary>
        /// Gets or sets the line of the whole route.
        /// </summary>
        public LineString Path { get; set; }

        /// <summary>
        /// Gets or sets the length of the route in meters.
        /// </summary>
        public double DistanceInMeters { get; set; }

        /// <summary>
        /// Gets or sets how long the route takes.
        /// </summary>
        public TimeSpan Duration { get; set; }

        /// <summary>
        /// Gets or sets the parts between waypoints, in order.
        /// </summary>
        public List<RouteLeg> Legs { get; set; }
    }
}
