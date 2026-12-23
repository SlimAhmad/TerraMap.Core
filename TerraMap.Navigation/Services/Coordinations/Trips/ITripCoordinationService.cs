// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Navigation.Models.Services.Foundations.Trips;

namespace TerraMap.Navigation.Services.Coordinations.Trips
{
    internal interface ITripCoordinationService
    {
        ValueTask<Trip> StartTripAsync(
            Trip trip,
            CancellationToken cancellationToken = default);

        ValueTask<Trip> AdvanceTripByIdAsync(
            Guid tripId,
            CancellationToken cancellationToken = default);

        ValueTask<Trip> StopTripByIdAsync(
            Guid tripId,
            CancellationToken cancellationToken = default);
    }
}
