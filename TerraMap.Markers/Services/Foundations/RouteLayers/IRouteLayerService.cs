// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Markers.Models.Routes;
using TerraMap.Markers.Models.Services.Foundations.RouteProgresses;

namespace TerraMap.Markers.Services.Foundations.RouteLayers
{
    internal interface IRouteLayerService
    {
        ValueTask AddOrModifyRouteAsync(
            MarkerRoute markerRoute,
            CancellationToken cancellationToken = default);

        ValueTask ModifyRouteProgressAsync(
            RouteProgress routeProgress,
            TimeSpan movementDuration,
            CancellationToken cancellationToken = default);

        ValueTask RemoveRouteByMarkerIdAsync(
            string markerId,
            CancellationToken cancellationToken = default);
    }
}
