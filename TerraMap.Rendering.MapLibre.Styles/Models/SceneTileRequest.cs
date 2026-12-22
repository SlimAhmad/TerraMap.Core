// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Tiles;

namespace TerraMap.Rendering.MapLibre.Styles.Models
{
    internal class SceneTileRequest
    {
        public string SourceId { get; set; }
        public TileCoordinate TileCoordinate { get; set; }
    }
}
