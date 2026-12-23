// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Navigation.Brokers.Loggings;
using TerraMap.Navigation.Brokers.TripStorages;
using TerraMap.Navigation.Models.Services.Foundations.Trips;

namespace TerraMap.Navigation.Services.Foundations.Trips
{
    internal partial class TripService : ITripService
    {
        private readonly ITripStorageBroker tripStorageBroker;
        private readonly ILoggingBroker loggingBroker;

        public TripService(ITripStorageBroker tripStorageBroker, ILoggingBroker loggingBroker)
        {
            this.tripStorageBroker = tripStorageBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<Trip> AddTripAsync(
            Trip trip,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateTrip(trip);


            return await this.tripStorageBroker.InsertTripAsync(trip, cancellationToken);
        }, cancellationToken);

        public ValueTask<Trip> RetrieveTripByIdAsync(
            Guid tripId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            Trip maybeTrip =
                await this.tripStorageBroker.SelectTripByIdAsync(tripId, cancellationToken);

            ValidateTripExists(maybeTrip, tripId);

            return maybeTrip;
        }, cancellationToken);

        public ValueTask<Trip> ModifyTripAsync(
            Trip trip,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateTrip(trip);

            return await this.tripStorageBroker.UpdateTripAsync(trip, cancellationToken);
        }, cancellationToken);

        public ValueTask<Trip> RemoveTripByIdAsync(
            Guid tripId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            Trip maybeTrip =
                await this.tripStorageBroker.SelectTripByIdAsync(tripId, cancellationToken);

            ValidateTripExists(maybeTrip, tripId);

            return await this.tripStorageBroker.DeleteTripAsync(maybeTrip, cancellationToken);
        }, cancellationToken);
    }
}
