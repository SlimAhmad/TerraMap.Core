// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Layers;

namespace TerraMap.Rendering.Mapbox.Brokers.Mapboxes
{
    internal partial interface IMapboxBroker
    {
        ValueTask InsertLayerAsync(
            MapLayer mapLayer,
            string nextMapLayerId,
            CancellationToken cancellationToken = default);

        ValueTask<List<MapLayer>> SelectAllLayersAsync();
        ValueTask DeleteLayerByIdAsync(string mapLayerId, CancellationToken cancellationToken = default);
    }
}
