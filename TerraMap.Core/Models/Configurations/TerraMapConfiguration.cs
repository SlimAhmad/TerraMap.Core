// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Microsoft.Extensions.Logging;
using TerraMap.Abstractions.Tiles;

namespace TerraMap.Core.Models.Configurations
{
    /// <summary>
    /// Represents the providers and settings of one TerraMap client.
    /// </summary>
    public class TerraMapConfiguration
    {
        /// <summary>
        /// Gets or sets the source of map tiles, or null if the app doesn't use tiles.
        /// </summary>
        public ITileProvider TileProvider { get; set; }

        /// <summary>
        /// Gets or sets where TerraMap writes its logs, or null to write none.
        /// </summary>
        public ILoggerFactory LoggerFactory { get; set; }
    }
}
