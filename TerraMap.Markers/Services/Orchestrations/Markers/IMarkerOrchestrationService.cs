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

namespace TerraMap.Markers.Services.Orchestrations.Markers
{
    internal interface IMarkerOrchestrationService
    {
        /// <summary>
        /// Shows new markers and starts to move the others. Returns whether the caller must refresh
        /// the markers to move them.
        /// </summary>
        ValueTask<bool> AddOrModifyMarkersAsync(
            List<MarkerAnnotation> markers,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Draws the markers where they are now. Returns whether any of them still moves.
        /// </summary>
        ValueTask<bool> RefreshMarkersAsync(CancellationToken cancellationToken = default);

        ValueTask RemoveMarkerByIdAsync(string markerId, CancellationToken cancellationToken = default);

        ValueTask FollowMarkerAsync(
            MarkerCamera markerCamera,
            Action gestureHandler,
            CancellationToken cancellationToken = default);

        ValueTask StopFollowingAsync(CancellationToken cancellationToken = default);
    }
}
