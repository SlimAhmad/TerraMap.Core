// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Annotations;
using TerraMap.Markers.Models.Cameras;

namespace TerraMap.Markers.Services.Foundations.MarkerCameras
{
    internal interface IMarkerCameraService
    {
        ValueTask FollowMarkerAsync(
            MarkerCamera markerCamera,
            Action gestureHandler,
            CancellationToken cancellationToken = default);

        ValueTask ModifyCameraAsync(
            List<MarkerAnnotation> markers,
            CancellationToken cancellationToken = default);

        ValueTask StopFollowingAsync(CancellationToken cancellationToken = default);
    }
}
