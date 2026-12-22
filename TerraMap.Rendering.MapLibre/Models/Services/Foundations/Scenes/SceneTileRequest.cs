// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Tiles;

namespace TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes
{
    internal class SceneTileRequest
    {
        public string SourceId { get; set; }
        public TileCoordinate TileCoordinate { get; set; }
    }
}
