// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Navigation.Models.Services.Foundations.Trips;

namespace TerraMap.Navigation.Services.Foundations.Trips
{
    internal interface ITripService
    {
        ValueTask<Trip> AddTripAsync(
            Trip trip,
            CancellationToken cancellationToken = default);

        ValueTask<Trip> RetrieveTripByIdAsync(
            Guid tripId,
            CancellationToken cancellationToken = default);

        ValueTask<Trip> ModifyTripAsync(
            Trip trip,
            CancellationToken cancellationToken = default);

        ValueTask<Trip> RemoveTripByIdAsync(
            Guid tripId,
            CancellationToken cancellationToken = default);
    }
}
