// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Microsoft.Extensions.Logging;

namespace TerraMap.Providers.Nominatim.Models.Configurations
{
    /// <summary>
    /// Represents the settings of the Nominatim providers.
    /// </summary>
    public class NominatimConfiguration
    {
        /// <summary>
        /// Gets or sets the name of the provider.
        /// </summary>
        public string Name { get; set; } = "Nominatim";

        /// <summary>
        /// Gets or sets the address of the Nominatim server, for example "http://localhost:8080".
        /// It's required, and there's no default server.
        /// </summary>
        /// <remarks>
        /// OpenStreetMap's own server has a usage policy: at most one request a second for the
        /// whole app, no searching while the user types, and no large jobs. See
        /// https://operations.osmfoundation.org/policies/nominatim.
        /// </remarks>
        public string ServerUrl { get; set; }

        /// <summary>
        /// Gets or sets the name and version of the app, for example "FleetApp/1.0".
        /// It's required, because public servers refuse apps that don't say who they are.
        /// </summary>
        public string UserAgent { get; set; }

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
