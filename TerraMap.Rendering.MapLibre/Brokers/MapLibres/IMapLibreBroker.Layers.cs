// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using TerraMap.Abstractions.Layers;

namespace TerraMap.Rendering.MapLibre.Brokers.MapLibres
{
    internal partial interface IMapLibreBroker
    {
        ValueTask InsertLayerAsync(MapLayer mapLayer, string nextMapLayerId);
        ValueTask<List<MapLayer>> SelectAllLayersAsync();
        ValueTask DeleteLayerByIdAsync(string mapLayerId);
    }
}
