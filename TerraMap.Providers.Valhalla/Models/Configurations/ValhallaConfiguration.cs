// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Microsoft.Extensions.Logging;

namespace TerraMap.Providers.Valhalla.Models.Configurations
{
    /// <summary>
    /// Represents the settings of the Valhalla providers.
    /// </summary>
    public class ValhallaConfiguration
    {
        /// <summary>
        /// Gets or sets the name of the provider.
        /// </summary>
        public string Name { get; set; } = "Valhalla";

        /// <summary>
        /// Gets or sets the address of the Valhalla server, for example "http://localhost:8002".
        /// It's required, because there's no default server.
        /// </summary>
        public string ServerUrl { get; set; }

        /// <summary>
        /// Gets or sets the name and version of the app, for example "FleetApp/1.0".
        /// </summary>
        public string UserAgent { get; set; } = "TerraMap";

        /// <summary>
        /// Gets or sets how many waypoints the server allows in a route.
        /// The default is Valhalla's own default for cars and trucks.
        /// </summary>
        public int MaximumWaypointCount { get; set; } = 20;

        /// <summary>
        /// Gets or sets how many origins and destinations the server allows in a route matrix together.
        /// The default fits Valhalla's own default of 2500 pairs.
        /// </summary>
        public int MaximumMatrixCoordinateCount { get; set; } = 100;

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
