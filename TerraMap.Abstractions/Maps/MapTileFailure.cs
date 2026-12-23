// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Abstractions.Maps
{
    /// <summary>
    /// Describes a tile that the map couldn't load, for example because the server refused it.
    /// </summary>
    public class MapTileFailure
    {
        /// <summary>
        /// Gets or sets the id of the source that the tile belongs to. The source can be a part of the
        /// map style.
        /// </summary>
        public string SourceId { get; set; }

        /// <summary>
        /// Gets or sets the HTTP status that the server answered with, such as 429 for too many
        /// requests. It's null if there was no answer or if the renderer doesn't know the status.
        /// </summary>
        public int? StatusCode { get; set; }
    }
}
