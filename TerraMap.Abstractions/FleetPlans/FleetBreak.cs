// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;

namespace TerraMap.Abstractions.FleetPlans
{
    /// <summary>
    /// Represents a rest that the driver of a vehicle must take.
    /// </summary>
    public class FleetBreak
    {
        /// <summary>
        /// Gets or sets how long the driver rests.
        /// </summary>
        public TimeSpan Duration { get; set; }

        /// <summary>
        /// Gets or sets when the rest may begin, or null for any time in the working hours. For a rest after
        /// at most 4 hours, let the time window end 4 hours after the working hours start.
        /// </summary>
        public List<TimeWindow> TimeWindows { get; set; }
    }
}
