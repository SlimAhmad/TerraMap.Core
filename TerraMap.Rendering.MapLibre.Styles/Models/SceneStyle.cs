// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Tiles;

namespace TerraMap.Rendering.MapLibre.Styles.Models
{
    internal class SceneStyle
    {
        public MapStyle Style { get; set; }
        public TileCapabilities TileCapabilities { get; set; }
    }
}
