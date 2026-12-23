// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;

namespace TerraMap.Abstractions.RouteMatrices
{
    /// <summary>
    /// Represents how long it takes to go from one origin to one destination.
    /// </summary>
    public class RouteMatrixCell
    {
        /// <summary>
        /// Gets or sets the position of the origin in the request, counted from zero.
        /// </summary>
        public int OriginIndex { get; set; }

        /// <summary>
        /// Gets or sets the position of the destination in the request, counted from zero.
        /// </summary>
        public int DestinationIndex { get; set; }

        /// <summary>
        /// Gets or sets how long the way takes, or null if there is no way.
        /// </summary>
        public TimeSpan? Duration { get; set; }

        /// <summary>
        /// Gets or sets the length of the way in meters, or null if there is no way or the provider
        /// doesn't tell.
        /// </summary>
        public double? DistanceInMeters { get; set; }
    }
}
