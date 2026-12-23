// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;

namespace TerraMap.Abstractions.FleetPlans
{
    /// <summary>
    /// Represents a part of a day.
    /// </summary>
    public class TimeWindow
    {
        /// <summary>
        /// Gets or sets when it starts.
        /// </summary>
        public DateTimeOffset Start { get; set; }

        /// <summary>
        /// Gets or sets when it ends.
        /// </summary>
        public DateTimeOffset End { get; set; }
    }
}
