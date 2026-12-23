// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Navigation.Models.Services.Foundations.Trips;

namespace TerraMap.Navigation.Brokers.TripStorages
{
    internal interface ITripStorageBroker
    {
        ValueTask<Trip> InsertTripAsync(Trip trip, CancellationToken cancellationToken = default);
        ValueTask<Trip> SelectTripByIdAsync(Guid tripId, CancellationToken cancellationToken = default);
        ValueTask<Trip> UpdateTripAsync(Trip trip, CancellationToken cancellationToken = default);
        ValueTask<Trip> DeleteTripAsync(Trip trip, CancellationToken cancellationToken = default);
    }
}
