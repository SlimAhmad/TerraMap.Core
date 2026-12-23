// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.NavigationSessions;

namespace TerraMap.Providers.Mapbox.Services.Orchestrations.MapboxTrips
{
    internal interface IMapboxTripOrchestrationService
    {
        ValueTask<NavigationSession> StartTripAsync(
            NavigationRequest navigationRequest,
            CancellationToken cancellationToken = default);

        ValueTask<NavigationProgress> GuideTripByIdAsync(
            Guid tripId,
            CancellationToken cancellationToken = default);

        ValueTask<NavigationSession> StopTripByIdAsync(
            Guid tripId,
            CancellationToken cancellationToken = default);
    }
}
