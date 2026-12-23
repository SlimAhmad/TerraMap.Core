// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Navigation.Models.Services.Foundations.Trips;

namespace TerraMap.Navigation.Brokers.TripStorages
{
    // Holds only the trips that are running. A route is dropped when its trip ends, because the
    // terms of some route providers forbid keeping it.
    internal class TripStorageBroker : ITripStorageBroker
    {
        private readonly ConcurrentDictionary<Guid, Trip> trips = new ConcurrentDictionary<Guid, Trip>();

        public async ValueTask<Trip> InsertTripAsync(Trip trip, CancellationToken cancellationToken = default)
        {
            this.trips[trip.Id] = trip;

            return trip;
        }

        public async ValueTask<Trip> SelectTripByIdAsync(Guid tripId, CancellationToken cancellationToken = default) =>
            this.trips.GetValueOrDefault(tripId);

        public async ValueTask<Trip> UpdateTripAsync(Trip trip, CancellationToken cancellationToken = default)
        {
            this.trips[trip.Id] = trip;

            return trip;
        }

        public async ValueTask<Trip> DeleteTripAsync(Trip trip, CancellationToken cancellationToken = default)
        {
            this.trips.TryRemove(trip.Id, out _);

            return trip;
        }
    }
}
