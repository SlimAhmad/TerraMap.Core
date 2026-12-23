// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Microsoft.Extensions.Logging;

namespace TerraMap.Providers.Mapbox.Models.Configurations
{
    /// <summary>
    /// Represents the settings of the Mapbox providers.
    /// </summary>
    public class MapboxConfiguration
    {
        /// <summary>
        /// Gets or sets the public access token of the app's own Mapbox account. It's required. Read it
        /// from an environment variable or a secret store, and never put it in the source code.
        /// </summary>
        public string AccessToken { get; set; }

        /// <summary>
        /// Gets or sets the account that owns the style.
        /// </summary>
        public string StyleOwner { get; set; } = "mapbox";

        /// <summary>
        /// Gets or sets the style to draw. Mapbox can't draw its Standard styles as raster tiles.
        /// </summary>
        public string StyleId { get; set; } = "streets-v12";

        /// <summary>
        /// Gets or sets the width and height of a tile on the map, 512 or 256. Mapbox bills each tile,
        /// and a map needs four times as many tiles of 256.
        /// </summary>
        public int TileSize { get; set; } = 512;

        /// <summary>
        /// Gets or sets a value indicating whether tiles have twice the pixels, for sharper screens.
        /// </summary>
        public bool IsHighDensity { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether tiles may be kept on disk. Turn it on only in an app
        /// that runs on the user's own device: Mapbox's terms allow it there for up to thirty days.
        /// </summary>
        public bool IsPersistentCachingAllowed { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether driving routes and times take the traffic into
        /// account. Mapbox then allows 10 instead of 25 coordinates in a route matrix.
        /// </summary>
        public bool IsTrafficIncluded { get; set; }

        /// <summary>
        /// Gets or sets the credit that must be visible on the map or with the results.
        /// </summary>
        public string Attribution { get; set; } = "© Mapbox © OpenStreetMap";

        /// <summary>
        /// Gets or sets the address of the Mapbox API.
        /// </summary>
        public string BaseUrl { get; set; } = "https://api.mapbox.com";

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
