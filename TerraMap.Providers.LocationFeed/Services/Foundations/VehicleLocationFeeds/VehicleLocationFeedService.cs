// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.VehicleLocations;
using TerraMap.Providers.LocationFeed.Brokers.Loggings;
using TerraMap.Providers.LocationFeed.Brokers.VehicleLocationFeeds;
using TerraMap.Providers.LocationFeed.Models.Brokers.VehicleLocationFeeds;

namespace TerraMap.Providers.LocationFeed.Services.Foundations.VehicleLocationFeeds
{
    internal partial class VehicleLocationFeedService : IVehicleLocationFeedService
    {
        private readonly IVehicleLocationFeedBroker vehicleLocationFeedBroker;
        private readonly ILoggingBroker loggingBroker;

        public VehicleLocationFeedService(
            IVehicleLocationFeedBroker vehicleLocationFeedBroker,
            ILoggingBroker loggingBroker)
        {
            this.vehicleLocationFeedBroker = vehicleLocationFeedBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<List<VehicleLocation>> AddVehicleLocationsAsync(
            List<VehicleLocation> vehicleLocations,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateVehicleLocationsOnAdd(vehicleLocations);

            VehicleLocationState newState = await UpdateStateAsync(
                currentState => CreateStateWithLocations(currentState, vehicleLocations),
                cancellationToken);

            return vehicleLocations.Select(vehicleLocation =>
                newState.Entries[vehicleLocation.VehicleId].VehicleLocation)
                    .ToList();
        }, cancellationToken);

        public ValueTask<VehicleLocation> RemoveVehicleLocationByIdAsync(
            string vehicleId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateVehicleIdOnRemove(vehicleId);

            VehicleLocationState newState = await UpdateStateAsync(
                currentState => CreateStateWithoutVehicle(currentState, vehicleId),
                cancellationToken);

            return newState.Entries.GetValueOrDefault(vehicleId)?.VehicleLocation;
        }, cancellationToken);

        public ValueTask<VehicleLocationUpdate> RetrieveVehicleLocationsAsync(
            VehicleLocationRequest vehicleLocationRequest,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateVehicleLocationRequestIsNotNull(vehicleLocationRequest);

            VehicleLocationState state =
                await this.vehicleLocationFeedBroker.SelectStateAsync(cancellationToken);

            while (state.Version <= vehicleLocationRequest.ChangedAfterVersion)
            {
                state = await this.vehicleLocationFeedBroker.SelectNextStateAsync(state, cancellationToken);
            }

            return CreateUpdate(state, vehicleLocationRequest.ChangedAfterVersion);
        }, cancellationToken);

        // Starts again from the newest state if another caller changed it in the meantime.
        private async ValueTask<VehicleLocationState> UpdateStateAsync(
            Func<VehicleLocationState, VehicleLocationState> createState,
            CancellationToken cancellationToken)
        {
            while (true)
            {
                VehicleLocationState currentState =
                    await this.vehicleLocationFeedBroker.SelectStateAsync(cancellationToken);

                VehicleLocationState newState = createState(currentState);

                bool isUpdated = ReferenceEquals(newState, currentState)
                    || await this.vehicleLocationFeedBroker.TryUpdateStateAsync(
                        newState,
                        currentState,
                        cancellationToken);

                if (isUpdated)
                {
                    return newState;
                }
            }
        }

        private static VehicleLocationState CreateStateWithLocations(
            VehicleLocationState currentState,
            List<VehicleLocation> vehicleLocations)
        {
            long newVersion = currentState.Version + 1;
            ImmutableDictionary<string, VehicleLocationEntry> newEntries = currentState.Entries;

            foreach (VehicleLocation vehicleLocation in vehicleLocations)
            {
                VehicleLocationEntry knownEntry = newEntries.GetValueOrDefault(vehicleLocation.VehicleId);

                bool isLate =
                    knownEntry?.VehicleLocation.Location.RecordedAt >= vehicleLocation.Location.RecordedAt;

                if (isLate is false)
                {
                    newEntries = newEntries.SetItem(
                        vehicleLocation.VehicleId,
                        new VehicleLocationEntry { Version = newVersion, VehicleLocation = vehicleLocation });
                }
            }

            return ReferenceEquals(newEntries, currentState.Entries)
                ? currentState
                : new VehicleLocationState { Version = newVersion, Entries = newEntries };
        }

        private static VehicleLocationState CreateStateWithoutVehicle(
            VehicleLocationState currentState,
            string vehicleId)
        {
            long newVersion = currentState.Version + 1;
            VehicleLocationEntry knownEntry = currentState.Entries.GetValueOrDefault(vehicleId);

            if (knownEntry is null or { IsRemoved: true })
            {
                return currentState;
            }

            var removedEntry = new VehicleLocationEntry
            {
                Version = newVersion,
                VehicleLocation = knownEntry.VehicleLocation,
                IsRemoved = true
            };

            return new VehicleLocationState
            {
                Version = newVersion,
                Entries = currentState.Entries.SetItem(vehicleId, removedEntry)
            };
        }

        private static VehicleLocationUpdate CreateUpdate(VehicleLocationState state, long? changedAfterVersion)
        {
            VehicleLocationEntry[] changedEntries = state.Entries.Values
                .Where(entry => changedAfterVersion is null || entry.Version > changedAfterVersion)
                    .ToArray();

            return new VehicleLocationUpdate
            {
                Version = state.Version,

                VehicleLocations = changedEntries.Where(entry => entry.IsRemoved is false)
                    .Select(entry => entry.VehicleLocation)
                        .ToList(),

                RemovedVehicleIds = changedEntries.Where(entry => entry.IsRemoved && changedAfterVersion is not null)
                    .Select(entry => entry.VehicleLocation.VehicleId)
                        .ToList()
            };
        }
    }
}
