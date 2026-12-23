// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Markers.Models.Routes;

namespace TerraMap.Markers.Brokers.Maps
{
    internal partial interface IMapBroker
    {
        ValueTask<bool> SelectIsRouteCreatedAsync(string markerId);
        ValueTask InsertOrUpdateRouteAsync(MarkerRoute markerRoute, CancellationToken cancellationToken = default);

        ValueTask UpdateRemainingRouteAsync(
            string markerId,
            List<Coordinate> remainingCoordinates,
            CancellationToken cancellationToken = default);

        ValueTask UpdateRemainingRouteStartAsync(
            string markerId,
            double travelledFraction,
            TimeSpan movementDuration,
            CancellationToken cancellationToken = default);

        ValueTask DeleteRouteByMarkerIdAsync(string markerId, CancellationToken cancellationToken = default);
    }
}
