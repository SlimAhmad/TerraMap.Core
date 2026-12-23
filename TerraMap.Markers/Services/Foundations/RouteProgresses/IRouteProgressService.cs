// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Annotations;
using TerraMap.Markers.Models.Routes;
using TerraMap.Markers.Models.Services.Foundations.RouteProgresses;

namespace TerraMap.Markers.Services.Foundations.RouteProgresses
{
    internal interface IRouteProgressService
    {
        ValueTask<RouteProgress> AddOrModifyRouteAsync(
            MarkerRoute markerRoute,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Moves the progress of routes to where their markers are now. Returns the ones that have
        /// changed.
        /// </summary>
        ValueTask<List<RouteProgress>> ModifyRouteProgressesAsync(
            List<MarkerAnnotation> markers,
            CancellationToken cancellationToken = default);

        ValueTask RemoveRouteByMarkerIdAsync(string markerId, CancellationToken cancellationToken = default);
    }
}
