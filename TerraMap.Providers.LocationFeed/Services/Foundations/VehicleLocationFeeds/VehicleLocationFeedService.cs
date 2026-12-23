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

        public async ValueTask<List<VehicleLocation>> AddVehicleLocationsAsync(
            List<VehicleLocation> vehicleLocations,
            CancellationToken cancellationToken = default)
        {
            VehicleLocationState currentState =
                await this.vehicleLocationFeedBroker.SelectStateAsync(cancellationToken);

            VehicleLocationState newState = CreateStateWithLocations(currentState, vehicleLocations);
            await this.vehicleLocationFeedBroker.TryUpdateStateAsync(newState, currentState, cancellationToken);

            return vehicleLocations.Select(vehicleLocation =>
                newState.Entries[vehicleLocation.VehicleId].VehicleLocation)
                    .ToList();
        }

        private static VehicleLocationState CreateStateWithLocations(
            VehicleLocationState currentState,
            List<VehicleLocation> vehicleLocations)
        {
            long newVersion = currentState.Version + 1;
            ImmutableDictionary<string, VehicleLocationEntry> newEntries = currentState.Entries;

            foreach (VehicleLocation vehicleLocation in vehicleLocations)
            {
                newEntries = newEntries.SetItem(
                    vehicleLocation.VehicleId,
                    new VehicleLocationEntry { Version = newVersion, VehicleLocation = vehicleLocation });
            }

            return new VehicleLocationState { Version = newVersion, Entries = newEntries };
        }
    }
}
