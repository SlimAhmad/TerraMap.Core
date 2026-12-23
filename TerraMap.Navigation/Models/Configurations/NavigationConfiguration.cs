// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.Routes;
using TerraMap.Abstractions.VoiceInstructions;

namespace TerraMap.Navigation.Models.Configurations
{
    /// <summary>
    /// Represents the providers and settings of the navigation engine.
    /// </summary>
    public class NavigationConfiguration
    {
        /// <summary>
        /// Gets or sets the source of routes. It is required, because the engine asks for a new route
        /// when the traveller leaves the old one.
        /// </summary>
        public IRouteProvider RouteProvider { get; set; }

        /// <summary>
        /// Gets or sets the source of locations. It is required.
        /// </summary>
        public ILocationProvider LocationProvider { get; set; }

        /// <summary>
        /// Gets or sets what speaks the instructions, or null for a silent trip.
        /// </summary>
        public IVoiceProvider VoiceProvider { get; set; }

        /// <summary>
        /// Gets or sets how far from the route a location may be in meters before it counts as off
        /// the route. A location that is less accurate than this gets as much room as its error.
        /// </summary>
        public double MaximumRouteDistanceInMeters { get; set; } = 50;

        /// <summary>
        /// Gets or sets how many locations in a row must be off the route before the engine asks for
        /// a new one.
        /// </summary>
        public int OffRouteLocationCount { get; set; } = 3;

        /// <summary>
        /// Gets or sets how close to the end of the route the traveller has arrived, in meters.
        /// </summary>
        public double ArrivalDistanceInMeters { get; set; } = 25;

        /// <summary>
        /// Gets or sets the distances to a maneuver at which its instruction is spoken, in meters.
        /// </summary>
        public List<double> InstructionDistancesInMeters { get; set; } = [500, 50];

        /// <summary>
        /// Gets or sets where the engine writes its logs, or null to write none.
        /// </summary>
        public ILoggerFactory LoggerFactory { get; set; }
    }
}
