// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.Geometries;

namespace TerraMap.Abstractions.MatchedRoutes
{
    /// <summary>
    /// Represents a point that a receiver such as a GPS recorded.
    /// </summary>
    public class TracePoint
    {
        /// <summary>
        /// Gets or sets where the point is.
        /// </summary>
        public Coordinate Coordinate { get; set; }

        /// <summary>
        /// Gets or sets when the point was recorded, or null if it isn't known.
        /// </summary>
        public DateTimeOffset? RecordedAt { get; set; }

        /// <summary>
        /// Gets or sets how far off the point may be in meters, or null if it isn't known.
        /// </summary>
        public double? AccuracyInMeters { get; set; }
    }
}
