// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Markers.Models.Cameras;

namespace TerraMap.Markers.Brokers.Maps
{
    internal partial interface IMapBroker
    {
        ValueTask<bool> SelectIsPitchSupportedAsync();
        ValueTask<MarkerCamera> SelectMarkerCameraAsync();
        ValueTask UpdateMarkerCameraAsync(MarkerCamera markerCamera);
        ValueTask UpdateGestureHandlerAsync(Action gestureHandler);
        ValueTask UpdateCameraAsync(MapCamera mapCamera, CancellationToken cancellationToken = default);

        ValueTask UpdateFollowedFeatureAsync(
            string mapFeatureId,
            FeatureCamera featureCamera,
            CancellationToken cancellationToken = default);

        ValueTask DeleteFollowedFeatureAsync(CancellationToken cancellationToken = default);
    }
}
