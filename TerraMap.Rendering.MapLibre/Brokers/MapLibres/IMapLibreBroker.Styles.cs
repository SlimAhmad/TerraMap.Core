// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Rendering.MapLibre.Brokers.MapLibres
{
    internal partial interface IMapLibreBroker
    {
        ValueTask<List<MapStyle>> SelectAllStylesAsync();
        ValueTask<SceneStyle> SelectStyleAsync();
        ValueTask UpdateStyleAsync();
        ValueTask UpdateStyleAsync(SceneStyle sceneStyle);
    }
}
