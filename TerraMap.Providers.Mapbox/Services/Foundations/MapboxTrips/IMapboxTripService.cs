// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxTrips;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxTrips
{
    internal interface IMapboxTripService
    {
        ValueTask<NavigationSession> StartTripAsync(
            NavigationRequest navigationRequest,
            CancellationToken cancellationToken = default);

        ValueTask<MapboxTripUpdate> RetrieveTripUpdateByIdAsync(
            Guid tripId,
            CancellationToken cancellationToken = default);

        ValueTask<NavigationSession> StopTripByIdAsync(
            Guid tripId,
            CancellationToken cancellationToken = default);
    }
}
