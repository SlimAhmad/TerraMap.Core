// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.VehicleLocations;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Configurations;
using TerraMap.Providers.LocationFeed.Models.Configurations;

namespace TerraMap.Providers.LocationFeed.Tests.Acceptance.Clients.VehicleLocations
{
    public sealed partial class VehicleLocationClientTests : IAsyncDisposable
    {
        private readonly VehicleLocationFeedProvider vehicleLocationFeedProvider;
        private readonly TerraMapClient terraMapClient;

        public VehicleLocationClientTests()
        {
            this.vehicleLocationFeedProvider =
                new VehicleLocationFeedProvider(new VehicleLocationFeedConfiguration());

            var terraMapConfiguration = new TerraMapConfiguration();
            terraMapConfiguration.VehicleLocationProvider = this.vehicleLocationFeedProvider;
            this.terraMapClient = new TerraMapClient(terraMapConfiguration);
        }

        public ValueTask DisposeAsync() =>
            this.terraMapClient.DisposeAsync();

        private static VehicleLocation CreateVehicleLocation(string vehicleId, DateTimeOffset recordedAt)
        {
            return new VehicleLocation
            {
                VehicleId = vehicleId,

                Location = new Location
                {
                    Coordinate = new Coordinate { Latitude = 6.5, Longitude = 3.4 },
                    RecordedAt = recordedAt
                }
            };
        }
    }
}
