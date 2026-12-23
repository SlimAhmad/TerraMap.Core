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
    /// Represents a place where a vehicle stops for a job.
    /// </summary>
    public class FleetStop
    {
        /// <summary>
        /// Gets or sets where the vehicle stops.
        /// </summary>
        public Coordinate Location { get; set; }

        /// <summary>
        /// Gets or sets how long the stop takes.
        /// </summary>
        public TimeSpan ServiceDuration { get; set; }

        /// <summary>
        /// Gets or sets when the stop may begin, or null for any time.
        /// </summary>
        public List<TimeWindow> TimeWindows { get; set; }
    }
}
