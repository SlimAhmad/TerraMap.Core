// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Microsoft.Extensions.Logging;

namespace TerraMap.Providers.LocationFeed.Models.Configurations
{
    /// <summary>
    /// Represents the settings of the vehicle location feed.
    /// </summary>
    public class VehicleLocationFeedConfiguration
    {
        /// <summary>
        /// Gets or sets the name of the provider.
        /// </summary>
        public string Name { get; set; } = "VehicleLocationFeed";

        /// <summary>
        /// Gets or sets where the provider writes its logs, or null to write none.
        /// </summary>
        public ILoggerFactory LoggerFactory { get; set; }
    }
}
