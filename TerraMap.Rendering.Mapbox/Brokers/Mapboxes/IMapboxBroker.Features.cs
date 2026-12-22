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
        ValueTask<List<SceneFeature>> SelectFeaturesAsync(
            ScreenPoint screenPoint,
            List<string> mapLayerIds,
            CancellationToken cancellationToken = default);
    }
}
