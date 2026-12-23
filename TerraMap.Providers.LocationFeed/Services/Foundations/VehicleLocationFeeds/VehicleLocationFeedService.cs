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
            CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
