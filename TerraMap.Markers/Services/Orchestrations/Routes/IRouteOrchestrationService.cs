// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Annotations;
using TerraMap.Markers.Models.Routes;

namespace TerraMap.Markers.Services.Orchestrations.Routes
{
    internal interface IRouteOrchestrationService
    {
        ValueTask AddOrModifyRouteAsync(
            MarkerRoute markerRoute,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Moves the routes of the markers to where the markers are now.
        /// </summary>
        ValueTask ModifyRoutesAsync(
            List<MarkerAnnotation> markers,
            TimeSpan movementDuration,
            CancellationToken cancellationToken = default);

        ValueTask RemoveRouteByMarkerIdAsync(
            string markerId,
            CancellationToken cancellationToken = default);
    }
}
