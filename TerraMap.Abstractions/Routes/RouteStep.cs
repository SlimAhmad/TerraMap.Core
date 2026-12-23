// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.Geometries;

namespace TerraMap.Abstractions.Routes
{
    /// <summary>
    /// Represents a part of a leg that starts with a maneuver.
    /// </summary>
    public class RouteStep
    {
        /// <summary>
        /// Gets or sets the line of the step.
        /// </summary>
        public LineString Path { get; set; }

        /// <summary>
        /// Gets or sets the length of the step in meters.
        /// </summary>
        public double DistanceInMeters { get; set; }

        /// <summary>
        /// Gets or sets how long the step takes.
        /// </summary>
        public TimeSpan Duration { get; set; }

        /// <summary>
        /// Gets or sets the name of the road, or null if it has none.
        /// </summary>
        public string RoadName { get; set; }

        /// <summary>
        /// Gets or sets where the maneuver is.
        /// </summary>
        public Coordinate ManeuverCoordinate { get; set; }

        /// <summary>
        /// Gets or sets what to do at the start of the step.
        /// </summary>
        public RouteManeuverType ManeuverType { get; set; }

        /// <summary>
        /// Gets or sets the direction of the maneuver.
        /// </summary>
        public RouteManeuverDirection ManeuverDirection { get; set; }

        /// <summary>
        /// Gets or sets which exit of a roundabout to take, counted from one, or null.
        /// </summary>
        public int? RoundaboutExit { get; set; }

        /// <summary>
        /// Gets or sets the instruction in words, or null if the provider gives none.
        /// </summary>
        public string Instruction { get; set; }
    }
}
