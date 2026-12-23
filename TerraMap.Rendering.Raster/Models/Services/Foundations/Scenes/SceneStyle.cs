// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Tiles;

namespace TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes
{
    internal class SceneStyle
    {
        public MapStyle Style { get; set; }
        public TileCapabilities TileCapabilities { get; set; }
    }
}
