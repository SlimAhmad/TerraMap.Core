// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;

namespace TerraMap.Abstractions.Tiles
{
    /// <summary>
    /// Represents one map tile and what its source says about reusing it.
    /// </summary>
    public class Tile
    {
        /// <summary>
        /// Gets or sets the address of the tile.
        /// </summary>
        public TileCoordinate Coordinate { get; set; }

        /// <summary>
        /// Gets or sets the encoded tile, for example the bytes of a PNG image.
        /// </summary>
        public byte[] Content { get; set; }

        /// <summary>
        /// Gets or sets the media type of the content, for example "image/png".
        /// </summary>
        public string ContentType { get; set; }

        /// <summary>
        /// Gets or sets the version tag that the source gave for the tile, or null.
        /// </summary>
        public string EntityTag { get; set; }

        /// <summary>
        /// Gets or sets when the source says the tile goes out of date, or null if it doesn't say.
        /// A tile without a date is kept in memory, but never on disk.
        /// </summary>
        public DateTimeOffset? ExpiresDate { get; set; }
    }
}
