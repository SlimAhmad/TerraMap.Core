// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.Geometries;

namespace TerraMap.Abstractions.Locations
{
    /// <summary>
    /// Represents where a device or a vehicle is.
    /// </summary>
    public class Location
    {
        /// <summary>
        /// Gets or sets where it is.
        /// </summary>
        public Coordinate Coordinate { get; set; }

        /// <summary>
        /// Gets or sets when the location was recorded.
        /// </summary>
        public DateTimeOffset RecordedAt { get; set; }

        /// <summary>
        /// Gets or sets how far off the location may be in meters, or null if it isn't known.
        /// </summary>
        public double? AccuracyInMeters { get; set; }

        /// <summary>
        /// Gets or sets where it is heading in degrees clockwise from north, or null if it isn't
        /// known.
        /// </summary>
        public double? HeadingInDegrees { get; set; }

        /// <summary>
        /// Gets or sets how fast it goes in meters per second, or null if it isn't known.
        /// </summary>
        public double? SpeedInMetersPerSecond { get; set; }

        /// <summary>
        /// Gets or sets how high it is above sea level in meters, or null if it isn't known.
        /// </summary>
        public double? AltitudeInMeters { get; set; }
    }
}
