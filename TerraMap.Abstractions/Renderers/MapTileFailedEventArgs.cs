// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Abstractions.Renderers
{
    /// <summary>
    /// Provides the tile that the map couldn't load.
    /// </summary>
    public class MapTileFailedEventArgs : EventArgs
    {
        public MapTileFailedEventArgs(MapTileFailure tileFailure) =>
            TileFailure = tileFailure;

        /// <summary>
        /// Gets the source of the tile and the answer of the server.
        /// </summary>
        public MapTileFailure TileFailure { get; }
    }
}
