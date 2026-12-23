// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geofences;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.VehicleLocations;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Configurations;

namespace TerraMap.Core.Tests.Acceptance.Clients.GeofenceAlerts
{
    /// <summary>
    /// Drives vehicles along the equator, where 0.0001 degrees of longitude are about 11 meters. The west
    /// zone ends and the east zone begins at longitude 0.
    /// </summary>
    public sealed partial class GeofenceAlertClientTests : IAsyncDisposable
    {
        private const string VehicleId = "driver";
        private static readonly DateTimeOffset startTime = DateTimeOffset.UtcNow;
        private static readonly Geofence westZone = CreateZone(id: "west", west: -0.01, east: 0);
        private static readonly Geofence eastZone = CreateZone(id: "east", west: 0, east: 0.01);
        private readonly TerraMapClient terraMapClient = new TerraMapClient(new TerraMapConfiguration());

        public ValueTask DisposeAsync() =>
            this.terraMapClient.DisposeAsync();

        private static Geofence CreateZone(string id, double west, double east)
        {
            return new Geofence
            {
                Id = id,

                Area = new Polygon
                {
                    OuterRing =
                    [
                        new Coordinate { Latitude = -0.01, Longitude = west },
                        new Coordinate { Latitude = -0.01, Longitude = east },
                        new Coordinate { Latitude = 0.01, Longitude = east },
                        new Coordinate { Latitude = 0.01, Longitude = west }
                    ]
                }
            };
        }

        private static VehicleLocation CreateVehicleLocation(
            int second,
            double longitude,
            string vehicleId = VehicleId)
        {
            return new VehicleLocation
            {
                VehicleId = vehicleId,

                Location = new Location
                {
                    Coordinate = new Coordinate { Latitude = 0, Longitude = longitude },
                    RecordedAt = startTime.AddSeconds(second)
                }
            };
        }

        private async ValueTask<List<GeofenceAlert>> TrackAsync(
            List<Geofence> geofences,
            params VehicleLocation[] vehicleLocations)
        {
            var geofenceAlertRequest = new GeofenceAlertRequest
            {
                Geofences = geofences,
                VehicleLocations = [.. vehicleLocations]
            };

            return await this.terraMapClient.GeofenceAlertClient.TrackVehicleLocationsAsync(
                geofenceAlertRequest,
                TestContext.Current.CancellationToken);
        }
    }
}
