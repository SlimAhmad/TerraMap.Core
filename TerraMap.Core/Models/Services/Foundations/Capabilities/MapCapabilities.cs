// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Tiles;

namespace TerraMap.Core.Models.Services.Foundations.Capabilities
{
    /// <summary>
    /// Describes what the registered providers can do. A provider type that isn't registered
    /// has null capabilities.
    /// </summary>
    public class MapCapabilities
    {
        /// <summary>
        /// Gets or sets the name of the registered tile provider, or null.
        /// </summary>
        public string TileProviderName { get; set; }

        /// <summary>
        /// Gets or sets what the registered tile provider can do, or null.
        /// </summary>
        public TileCapabilities Tiles { get; set; }
    }
}
