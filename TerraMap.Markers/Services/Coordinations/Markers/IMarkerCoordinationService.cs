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
using TerraMap.Markers.Models.Routes;

namespace TerraMap.Markers.Services.Coordinations.Markers
{
    internal interface IMarkerCoordinationService
    {
        /// <summary>
        /// Shows new markers and starts to move the others, with their routes. Returns whether the
        /// caller must refresh the markers to move them.
        /// </summary>
        ValueTask<bool> AddOrModifyMarkersAsync(
            List<MarkerAnnotation> markers,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Draws the markers and their routes where they are now. Returns whether any of them still
        /// moves.
        /// </summary>
        ValueTask<bool> RefreshMarkersAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Removes a marker and its route.
        /// </summary>
        ValueTask RemoveMarkerByIdAsync(
            string markerId,
            CancellationToken cancellationToken = default);

        ValueTask AddOrModifyRouteAsync(
            MarkerRoute markerRoute,
            CancellationToken cancellationToken = default);

        ValueTask RemoveRouteByMarkerIdAsync(
            string markerId,
            CancellationToken cancellationToken = default);

        ValueTask FollowMarkerAsync(
            MarkerCamera markerCamera,
            Action gestureHandler,
            CancellationToken cancellationToken = default);

        ValueTask StopFollowingAsync(CancellationToken cancellationToken = default);
    }
}
