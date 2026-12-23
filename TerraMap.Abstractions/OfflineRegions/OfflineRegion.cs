// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.Geometries;

namespace TerraMap.Abstractions.OfflineRegions
{
    /// <summary>
    /// Represents an area whose tiles are kept on disk, so that the map works there without a network.
    /// </summary>
    public class OfflineRegion
    {
        /// <summary>
        /// Gets or sets the id of the region.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the region.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the area of the region.
        /// </summary>
        public CoordinateBounds Bounds { get; set; }

        /// <summary>
        /// Gets or sets the lowest zoom level to keep.
        /// </summary>
        public int MinimumZoom { get; set; }

        /// <summary>
        /// Gets or sets the highest zoom level to keep. Each level has about four times as many tiles as
        /// the one before.
        /// </summary>
        public int MaximumZoom { get; set; }

        /// <summary>
        /// Gets or sets how many tiles the region has.
        /// </summary>
        public int TileCount { get; set; }

        /// <summary>
        /// Gets or sets how many of the tiles are on disk. The region is complete when it reaches
        /// <see cref="TileCount"/>.
        /// </summary>
        public int DownloadedTileCount { get; set; }

        /// <summary>
        /// Gets or sets when the download started.
        /// </summary>
        public DateTimeOffset CreatedDate { get; set; }

        /// <summary>
        /// Gets or sets when the region last changed.
        /// </summary>
        public DateTimeOffset UpdatedDate { get; set; }
    }
}
