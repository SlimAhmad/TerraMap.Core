// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using TerraMap.Abstractions.Routes;

namespace TerraMap.Providers.Osrm.Models.Configurations
{
    /// <summary>
    /// Represents the settings of the OSRM providers.
    /// </summary>
    public class OsrmConfiguration
    {
        /// <summary>
        /// Gets or sets the name of the provider.
        /// </summary>
        public string Name { get; set; } = "OSRM";

        /// <summary>
        /// Gets or sets the address of the OSRM server for each way to travel, for example
        /// "http://localhost:5000". An OSRM server knows only one way to travel, so apps that need
        /// more run a server for each. At least one is required, and there's no default server.
        /// </summary>
        public Dictionary<RouteProfile, string> ServerUrls { get; set; } = [];

        /// <summary>
        /// Gets or sets the name and version of the app, for example "FleetApp/1.0".
        /// </summary>
        public string UserAgent { get; set; } = "TerraMap";

        /// <summary>
        /// Gets or sets how many waypoints the server allows in a route.
        /// The default is OSRM's own default.
        /// </summary>
        public int MaximumWaypointCount { get; set; } = 500;

        /// <summary>
        /// Gets or sets how many origins and destinations the server allows in a route matrix.
        /// The default is OSRM's own default.
        /// </summary>
        public int MaximumMatrixCoordinateCount { get; set; } = 100;

        /// <summary>
        /// Gets or sets how many stops the server allows when it finds a fast order for them.
        /// The default is OSRM's own default.
        /// </summary>
        public int MaximumTripStopCount { get; set; } = 100;

        /// <summary>
        /// Gets or sets how many points the server allows in a trace.
        /// The default is OSRM's own default.
        /// </summary>
        public int MaximumTracePointCount { get; set; } = 100;

        /// <summary>
        /// Gets or sets the credit that must be visible with the results.
        /// </summary>
        public string Attribution { get; set; } = "© OpenStreetMap contributors";

        /// <summary>
        /// Gets or sets how long to wait for the server.
        /// </summary>
        public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(30);

        /// <summary>
        /// Gets or sets where the provider writes its logs, or null to write none.
        /// </summary>
        public ILoggerFactory LoggerFactory { get; set; }
    }
}
