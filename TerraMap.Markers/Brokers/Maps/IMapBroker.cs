// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Layers;

namespace TerraMap.Markers.Brokers.Maps
{
    internal partial interface IMapBroker
    {
        ValueTask<bool> SelectIsAnimatedAsync();
        ValueTask<bool> SelectIsLayerCreatedAsync();
        ValueTask InsertLayerAsync(List<MapFeature> mapFeatures, CancellationToken cancellationToken = default);
        ValueTask UpdateLayerAsync(List<MapFeature> mapFeatures, CancellationToken cancellationToken = default);

        ValueTask UpdateFeaturesAsync(
            List<MapFeature> mapFeatures,
            TimeSpan movementDuration,
            CancellationToken cancellationToken = default);

        ValueTask DeleteFeatureByIdAsync(string mapFeatureId, CancellationToken cancellationToken = default);
    }
}
