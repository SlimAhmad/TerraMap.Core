// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Tiles;

namespace TerraMap.Rendering.MapLibre.Styles.Models
{
    internal class SceneSource
    {
        public MapSource Source { get; set; }
        public TileCapabilities TileCapabilities { get; set; }
    }
}
