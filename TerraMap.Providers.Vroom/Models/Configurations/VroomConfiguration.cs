// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using TerraMap.Abstractions.Routes;

namespace TerraMap.Providers.Vroom.Models.Configurations
{
    /// <summary>
    /// Represents the settings of the VROOM provider.
    /// </summary>
    public class VroomConfiguration
    {
        /// <summary>
        /// Gets or sets the name of the provider.
        /// </summary>
        public string Name { get; set; } = "VROOM";

        /// <summary>
        /// Gets or sets the address of the VROOM server, for example "http://localhost:3000".
        /// It's required, because there's no default server.
        /// </summary>
        public string ServerUrl { get; set; }

        /// <summary>
        /// Gets or sets the name that the server's own configuration gives to each way to travel. Add a
        /// name for each routing server that VROOM can use. At least one is required.
        /// </summary>
        public Dictionary<RouteProfile, string> ProfileNames { get; set; } =
            new Dictionary<RouteProfile, string> { [RouteProfile.Driving] = "car" };

        /// <summary>
        /// Gets or sets the name and version of the app, for example "FleetApp/1.0".
        /// </summary>
        public string UserAgent { get; set; } = "TerraMap";

        /// <summary>
        /// Gets or sets how many vehicles the server allows in a plan.
        /// The default is the server's own default.
        /// </summary>
        public int MaximumVehicleCount { get; set; } = 200;

        /// <summary>
        /// Gets or sets how many jobs the server allows in a plan. The default is the server's own default.
        /// The server counts a job with both a pickup and a delivery as two.
        /// </summary>
        public int MaximumJobCount { get; set; } = 1000;

        /// <summary>
        /// Gets or sets the credit that must be visible with the results.
        /// </summary>
        public string Attribution { get; set; } = "© OpenStreetMap contributors";

        /// <summary>
        /// Gets or sets how long to wait for the server. Big plans can take long.
        /// </summary>
        public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(100);

        /// <summary>
        /// Gets or sets where the provider writes its logs, or null to write none.
        /// </summary>
        public ILoggerFactory LoggerFactory { get; set; }
    }
}
