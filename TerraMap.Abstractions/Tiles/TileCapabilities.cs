// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Abstractions.Tiles
{
    /// <summary>
    /// Describes what a tile provider can do and what its terms allow.
    /// </summary>
    public class TileCapabilities
    {
        /// <summary>
        /// Gets or sets the lowest zoom level the provider serves.
        /// </summary>
        public int MinimumZoom { get; set; }

        /// <summary>
        /// Gets or sets the highest zoom level the provider serves.
        /// </summary>
        public int MaximumZoom { get; set; }

        /// <summary>
        /// Gets or sets the width and height of a tile in pixels.
        /// </summary>
        public int TileSize { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether tiles may be kept on disk.
        /// </summary>
        public bool IsPersistentCachingAllowed { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether whole areas may be downloaded for offline use.
        /// </summary>
        public bool IsOfflineDownloadAllowed { get; set; }

        /// <summary>
        /// Gets or sets the credit that must be visible on the map, or null if none is required.
        /// </summary>
        public string Attribution { get; set; }
    }
}
