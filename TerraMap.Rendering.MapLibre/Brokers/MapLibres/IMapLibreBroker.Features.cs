// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes;
using TerraMap.Rendering.Skia.Models.Renderers;

namespace TerraMap.Rendering.MapLibre.Brokers.MapLibres
{
    internal partial interface IMapLibreBroker
    {
        ValueTask<List<SceneFeature>> SelectFeaturesAsync(ScreenPoint screenPoint, List<string> mapLayerIds);
    }
}
