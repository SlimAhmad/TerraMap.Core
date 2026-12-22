// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes
{
    internal class Scene
    {
        public MapState State { get; set; }
        public Dictionary<string, SceneSource> Sources { get; set; }
        public List<MapLayer> Layers { get; set; }
    }
}
