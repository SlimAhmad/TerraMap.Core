// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Rendering.Mapbox.Brokers.Mapboxes
{
    internal partial interface IMapboxBroker
    {
        ValueTask<List<MapStyle>> SelectAllStylesAsync();
        ValueTask<SceneStyle> SelectStyleAsync();
        ValueTask UpdateStyleAsync(SceneStyle sceneStyle, CancellationToken cancellationToken = default);

        ValueTask UpdateStyleOptionsAsync(
            MapStyleOptions mapStyleOptions,
            CancellationToken cancellationToken = default);
    }
}
