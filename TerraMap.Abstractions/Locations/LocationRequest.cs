// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;

namespace TerraMap.Abstractions.Locations
{
    /// <summary>
    /// Represents what to ask a location provider for.
    /// </summary>
    public class LocationRequest
    {
        /// <summary>
        /// Gets or sets the time after which the location must have been recorded, or null for the last
        /// known one. The provider waits until it has a newer location.
        /// </summary>
        public DateTimeOffset? RecordedAfter { get; set; }

        /// <summary>
        /// Gets or sets how far off the location may be in meters, or null for any.
        /// </summary>
        public double? MaximumErrorInMeters { get; set; }
    }
}
