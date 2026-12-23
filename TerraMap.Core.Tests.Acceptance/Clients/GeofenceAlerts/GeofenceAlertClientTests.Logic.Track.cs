// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Abstractions.Geofences;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.VehicleLocations;

namespace TerraMap.Core.Tests.Acceptance.Clients.GeofenceAlerts
{
    public sealed partial class GeofenceAlertClientTests
    {
        [Fact]
        public async Task ShouldTellWhenVehicleEntersAndLeavesZoneAsync()
        {
            // given
            VehicleLocation enteringLocation = CreateVehicleLocation(second: 1, longitude: 0.001);
            VehicleLocation leavingLocation = CreateVehicleLocation(second: 3, longitude: 0.011);

            // when
            List<GeofenceAlert> outsideAlerts =
                await TrackAsync([eastZone], CreateVehicleLocation(second: 0, longitude: -0.001));

            List<GeofenceAlert> enteredAlerts = await TrackAsync([eastZone], enteringLocation);

            List<GeofenceAlert> insideAlerts =
                await TrackAsync([eastZone], CreateVehicleLocation(second: 2, longitude: 0.005));

            List<GeofenceAlert> leftAlerts = await TrackAsync([eastZone], leavingLocation);

            // then
            outsideAlerts.Should().BeEmpty();
            insideAlerts.Should().BeEmpty();

            enteredAlerts.Should().BeEquivalentTo(
            [
                new GeofenceAlert
                {
                    Type = GeofenceAlertType.Entered,
                    VehicleId = VehicleId,
                    Geofence = eastZone,
                    Location = enteringLocation.Location
                }
            ]);

            leftAlerts.Should().BeEquivalentTo(
            [
                new GeofenceAlert
                {
                    Type = GeofenceAlertType.Left,
                    VehicleId = VehicleId,
                    Geofence = eastZone,
                    Location = leavingLocation.Location
                }
            ]);
        }

        [Fact]
        public async Task ShouldTellOnlyOnceWhenVehicleIsParkedAtEdgeAsync()
        {
            // given
            VehicleLocation[] jumpingLocations = Enumerable.Range(start: 0, count: 100)
                .Select(second => CreateVehicleLocation(second, longitude: second % 2 == 0 ? 0.0001 : -0.0001))
                    .ToArray();

            // when
            List<GeofenceAlert> actualGeofenceAlerts = await TrackAsync([eastZone], jumpingLocations);

            // then
            actualGeofenceAlerts.Should().ContainSingle()
                .Which.Type.Should().Be(GeofenceAlertType.Entered);
        }

        [Fact]
        public async Task ShouldTellThatVehicleLeftOneZoneAndEnteredNextAsync()
        {
            // given
            await TrackAsync([eastZone, westZone], CreateVehicleLocation(second: 0, longitude: -0.005));

            // when
            List<GeofenceAlert> actualGeofenceAlerts =
                await TrackAsync([eastZone, westZone], CreateVehicleLocation(second: 1, longitude: 0.005));

            // then
            actualGeofenceAlerts.Select(geofenceAlert => (geofenceAlert.Type, geofenceAlert.Geofence.Id))
                .Should().Equal((GeofenceAlertType.Left, "west"), (GeofenceAlertType.Entered, "east"));
        }

        [Fact]
        public async Task ShouldTrackLocationsInOrderOfTimeAsync()
        {
            // given
            VehicleLocation lateLocation = CreateVehicleLocation(second: 1, longitude: 0.005);

            // when
            List<GeofenceAlert> actualGeofenceAlerts = await TrackAsync(
                [eastZone],
                CreateVehicleLocation(second: 2, longitude: 0.02),
                CreateVehicleLocation(second: 0, longitude: 0.005));

            List<GeofenceAlert> lateGeofenceAlerts = await TrackAsync([eastZone], lateLocation);

            // then
            actualGeofenceAlerts.Select(geofenceAlert => geofenceAlert.Type)
                .Should().Equal(GeofenceAlertType.Entered, GeofenceAlertType.Left);

            lateGeofenceAlerts.Should().BeEmpty();
        }

        [Fact]
        public async Task ShouldTellWhenVehicleEntersAndLeavesCircleAsync()
        {
            // given
            var circle = new Geofence
            {
                Id = "pickup",
                Center = new Coordinate { Latitude = 0, Longitude = 0 },
                RadiusInMeters = 50
            };

            // when
            List<GeofenceAlert> actualGeofenceAlerts = await TrackAsync(
                [circle],
                CreateVehicleLocation(second: 0, longitude: -0.0006),
                CreateVehicleLocation(second: 1, longitude: 0.0004),
                CreateVehicleLocation(second: 2, longitude: 0.0006),
                CreateVehicleLocation(second: 3, longitude: 0.0007));

            // then
            actualGeofenceAlerts.Select(geofenceAlert =>
                (geofenceAlert.Type, geofenceAlert.Location.Coordinate.Longitude))
                    .Should().Equal((GeofenceAlertType.Entered, 0.0004), (GeofenceAlertType.Left, 0.0007));
        }

        [Fact]
        public async Task ShouldReturnEachAlertOnceIfLocationsOfManyVehiclesComeAtTheSameTimeAsync()
        {
            // given
            int vehicleCount = 200;
            int senderCount = 8;

            VehicleLocation[] outsideLocations = CreateVehicleLocations(second: 0, longitude: -0.005);
            VehicleLocation[] insideLocations = CreateVehicleLocations(second: 1, longitude: 0.005);
            await TrackAsync([eastZone], outsideLocations);

            // when
            List<GeofenceAlert>[] actualGeofenceAlerts = await Task.WhenAll(
                Enumerable.Range(start: 0, senderCount).Select(_ =>
                    Task.Run(async () => await TrackAsync([eastZone], insideLocations))));

            // then
            actualGeofenceAlerts.SelectMany(geofenceAlerts => geofenceAlerts)
                .Select(geofenceAlert => geofenceAlert.VehicleId)
                    .Should().BeEquivalentTo(insideLocations.Select(vehicleLocation => vehicleLocation.VehicleId));

            VehicleLocation[] CreateVehicleLocations(int second, double longitude)
            {
                return Enumerable.Range(start: 0, vehicleCount)
                    .Select(number => CreateVehicleLocation(second, longitude, vehicleId: $"driver-{number}"))
                        .ToArray();
            }
        }

        [Fact]
        public async Task ShouldForgetRemovedVehicleAsync()
        {
            // given
            await TrackAsync([eastZone], CreateVehicleLocation(second: 0, longitude: 0.005));

            // when
            List<string> actualGeofenceIds =
                await this.terraMapClient.GeofenceAlertClient.RemoveVehicleByIdAsync(
                    VehicleId,
                    TestContext.Current.CancellationToken);

            List<GeofenceAlert> actualGeofenceAlerts =
                await TrackAsync([eastZone], CreateVehicleLocation(second: 1, longitude: 0.005));

            // then
            actualGeofenceIds.Should().Equal("east");

            actualGeofenceAlerts.Should().ContainSingle()
                .Which.Type.Should().Be(GeofenceAlertType.Entered);
        }
    }
}
