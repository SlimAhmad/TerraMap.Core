// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using TerraMap.Abstractions.Geometries;

namespace TerraMap.Abstractions.MatchedRoutes
{
    /// <summary>
    /// Represents the roads that a trace, or a part of it, most likely followed.
    /// </summary>
    public class MatchedRoute
    {
        /// <summary>
        /// Gets or sets the line along the roads.
        /// </summary>
        public LineString Path { get; set; }

        /// <summary>
        /// Gets or sets the length of the line in meters.
        /// </summary>
        public double DistanceInMeters { get; set; }

        /// <summary>
        /// Gets or sets how long the way usually takes.
        /// </summary>
        public TimeSpan Duration { get; set; }

        /// <summary>
        /// Gets or sets how sure the provider is, from 0 to 1, or null if it doesn't tell.
        /// </summary>
        public double? Confidence { get; set; }

        /// <summary>
        /// Gets or sets the points that could be matched, in order.
        /// </summary>
        public List<MatchedPoint> Points { get; set; }
    }
}
