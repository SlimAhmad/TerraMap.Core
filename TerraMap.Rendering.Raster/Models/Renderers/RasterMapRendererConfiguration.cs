// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using TerraMap.Abstractions.Maps;
using TerraMap.Core.Clients.TerraMaps;

namespace TerraMap.Rendering.Raster.Models.Renderers
{
    /// <summary>
    /// Represents the settings of a raster map renderer.
    /// </summary>
    public class RasterMapRendererConfiguration
    {
        /// <summary>
        /// Gets or sets the clients that supply tiles. The key is the id of the raster source that
        /// uses the client. The renderer doesn't dispose the clients.
        /// </summary>
        public Dictionary<string, ITerraMapClient> TerraMapClients { get; set; } =
            new Dictionary<string, ITerraMapClient>();

        /// <summary>
        /// Gets or sets the styles that the user can choose while the map is shown. The renderer only
        /// draws raster tiles, so every style must have a <see cref="MapStyle.TileSourceId"/>.
        /// </summary>
        public List<MapStyle> MapStyles { get; set; } = new List<MapStyle>();

        /// <summary>
        /// Gets or sets how many decoded tiles to keep. Tiles on the screen are always kept. A tile
        /// of 256 by 256 pixels takes 256 KB.
        /// </summary>
        public int MaximumTileImageCount { get; set; } = 256;

        /// <summary>
        /// Gets or sets how many tiles to request at the same time.
        /// </summary>
        public int MaximumTileRequestCount { get; set; } = 4;

        /// <summary>
        /// Gets or sets how long to wait before asking again for a tile that failed.
        /// </summary>
        public TimeSpan TileRetryDelay { get; set; } = TimeSpan.FromSeconds(30);

        /// <summary>
        /// Gets or sets the factory for the logs, or null for no logs.
        /// </summary>
        public ILoggerFactory LoggerFactory { get; set; }
    }
}
