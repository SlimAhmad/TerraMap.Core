// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.Routes;
using TerraMap.Navigation.Models.Brokers.Geometries;
using TerraMap.Navigation.Models.Services.Foundations.Trips;

namespace TerraMap.Navigation.Services.Processings.Trips
{
    internal interface ITripProcessingService
    {
        ValueTask<Trip> StartTripAsync(
            Trip trip,
            CancellationToken cancellationToken = default);

        ValueTask<Trip> AdvanceTripAsync(
            Guid tripId,
            Location location,
            CancellationToken cancellationToken = default);

        ValueTask<Trip> RerouteTripAsync(
            Trip trip,
            Route route,
            CancellationToken cancellationToken = default);

        ValueTask<Trip> RetrieveTripByIdAsync(
            Guid tripId,
            CancellationToken cancellationToken = default);

        ValueTask<Trip> StopTripByIdAsync(
            Guid tripId,
            CancellationToken cancellationToken = default);
    }
}
