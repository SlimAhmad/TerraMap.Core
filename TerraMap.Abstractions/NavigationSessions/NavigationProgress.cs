// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.Routes;

namespace TerraMap.Abstractions.NavigationSessions
{
    /// <summary>
    /// Represents how far a trip has come.
    /// </summary>
    public class NavigationProgress
    {
        /// <summary>
        /// Gets or sets the id of the session.
        /// </summary>
        public Guid NavigationSessionId { get; set; }

        /// <summary>
        /// Gets or sets the state of the trip.
        /// </summary>
        public NavigationStatus Status { get; set; }

        /// <summary>
        /// Gets or sets the route that the trip follows now. It changes after a reroute.
        /// </summary>
        public Route Route { get; set; }

        /// <summary>
        /// Gets or sets the location that the progress is for.
        /// </summary>
        public Location Location { get; set; }

        /// <summary>
        /// Gets or sets the nearest point on the route, or null if the traveller is off the route.
        /// </summary>
        public Coordinate RouteCoordinate { get; set; }

        /// <summary>
        /// Gets or sets the step that the traveller is on.
        /// </summary>
        public RouteStep CurrentStep { get; set; }

        /// <summary>
        /// Gets or sets the step that comes next, or null on the last step.
        /// </summary>
        public RouteStep NextStep { get; set; }

        /// <summary>
        /// Gets or sets how far it is to the next step in meters.
        /// </summary>
        public double DistanceToNextStepInMeters { get; set; }

        /// <summary>
        /// Gets or sets how far it is to the destination in meters.
        /// </summary>
        public double RemainingDistanceInMeters { get; set; }

        /// <summary>
        /// Gets or sets how long it takes to the destination.
        /// </summary>
        public TimeSpan RemainingDuration { get; set; }
    }
}
