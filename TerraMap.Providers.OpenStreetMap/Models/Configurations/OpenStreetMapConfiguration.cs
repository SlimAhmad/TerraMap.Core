// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Microsoft.Extensions.Logging;

namespace TerraMap.Providers.OpenStreetMap.Models.Configurations
{
    /// <summary>
    /// Represents the settings of the OpenStreetMap tile provider.
    /// </summary>
    public class OpenStreetMapConfiguration
    {
        /// <summary>
        /// Gets or sets the name that cached tiles are stored under. Give each server its own name,
        /// so that their tiles never mix.
        /// </summary>
        public string Name { get; set; } = "OpenStreetMap";

        /// <summary>
        /// Gets or sets the name and version of the app, for example "FleetApp/1.0". It's required:
        /// the public OpenStreetMap servers block apps that don't identify themselves.
        /// </summary>
        public string UserAgent { get; set; }

        /// <summary>
        /// Gets or sets the address of a tile. The default is the public OpenStreetMap server.
        /// Any server that uses the same addresses works, for example one that you host.
        /// </summary>
        public string TileUrlTemplate { get; set; } = "https://tile.openstreetmap.org/{z}/{x}/{y}.png";

        /// <summary>
        /// Gets or sets the highest zoom level that the server has.
        /// </summary>
        public int MaximumZoom { get; set; } = 19;

        /// <summary>
        /// Gets or sets the credit that must be visible on the map.
        /// </summary>
        public string Attribution { get; set; } = "© OpenStreetMap contributors";

        /// <summary>
        /// Gets or sets whether whole areas may be downloaded in advance. Only set it for a server
        /// that allows this, such as your own: the public OpenStreetMap servers forbid it.
        /// </summary>
        public bool IsOfflineDownloadAllowed { get; set; }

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
