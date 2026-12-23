// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Geofences;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Abstractions.VehicleLocations;
using TerraMap.Blazor.Views.Components;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Configurations;
using TerraMap.Markers.Clients.Markers;
using TerraMap.Markers.Models.Configurations;
using TerraMap.Providers.LocationFeed;
using TerraMap.Providers.LocationFeed.Models.Configurations;

namespace TerraMap.Blazor.Tests.Acceptance
{
    /// <summary>
    /// Shows the vehicles of a feed on the map, the way an app with many drivers does.
    /// </summary>
    public abstract partial class WebMapRendererTests
    {
        private const string CarImageId = "car";

        [Fact]
        public async Task ShouldFollowVehicleOfFeedWithPopupAsync()
        {
            // given
            await using TerraMapClient fleetTerraMapClient = CreateFleetTerraMapClient(
                out VehicleLocationFeedProvider vehicleLocationFeed);
            await using MarkerClient markerClient = await CreateMarkerClientAsync();
            var geofences = new List<Geofence> { CreateGeofence(west: 5, east: 15) };
            double endX = center.X + 10 * PixelsPerDegree;

            this.mapTestSession.ShowMapContent<PopupComponent>(
                (nameof(PopupComponent.MarkerId), "driver-1"),
                (nameof(PopupComponent.Title), "Driver 1"),
                (nameof(PopupComponent.Distance), 20.0));

            // when
            await vehicleLocationFeed.AddVehicleLocationsAsync(
                [CreateVehicleLocation("driver-1", longitude: 0), CreateVehicleLocation("driver-2", longitude: -10)],
                TestContext.Current.CancellationToken);

            (long version, List<GeofenceAlert> firstGeofenceAlerts) =
                await ShowVehiclesAsync(fleetTerraMapClient, markerClient, geofences, changedAfterVersion: null);

            await WaitForPlaceAsync(PopupSelector, x => IsNear(x, center.X), bottom: center.Y - 20);

            await vehicleLocationFeed.AddVehicleLocationsAsync(
                [CreateVehicleLocation("driver-1", longitude: 10)],
                TestContext.Current.CancellationToken);

            (_, List<GeofenceAlert> secondGeofenceAlerts) =
                await ShowVehiclesAsync(fleetTerraMapClient, markerClient, geofences, version);

            // then
            await WaitForPlaceAsync(PopupSelector, x => IsNear(x, endX), bottom: center.Y - 20);
            firstGeofenceAlerts.Should().BeEmpty();

            secondGeofenceAlerts.Select(geofenceAlert => (geofenceAlert.Type, geofenceAlert.VehicleId))
                .Should().Equal((GeofenceAlertType.Entered, "driver-1"));
        }

        [Fact]
        public async Task ShouldDrawVehiclesOfFeedAsync()
        {
            RequireDrawing();

            // given
            await using TerraMapClient fleetTerraMapClient = CreateFleetTerraMapClient(
                out VehicleLocationFeedProvider vehicleLocationFeed);
            await using MarkerClient markerClient = await CreateMarkerClientAsync();
            var start = new ScreenPoint(X: center.X - 10 * PixelsPerDegree, Y: center.Y);
            var end = new ScreenPoint(X: center.X + 10 * PixelsPerDegree, Y: center.Y);

            await vehicleLocationFeed.AddVehicleLocationsAsync(
                [CreateVehicleLocation("driver-1", longitude: 0), CreateVehicleLocation("driver-2", longitude: -10)],
                TestContext.Current.CancellationToken);

            // when
            (long version, _) =
                await ShowVehiclesAsync(fleetTerraMapClient, markerClient, geofences: [], changedAfterVersion: null);

            await WaitForColorsAsync(secondColor, start, center);

            await vehicleLocationFeed.AddVehicleLocationsAsync(
                [CreateVehicleLocation("driver-1", longitude: 10)],
                TestContext.Current.CancellationToken);

            await ShowVehiclesAsync(fleetTerraMapClient, markerClient, geofences: [], version);

            // then
            await WaitForColorsAsync(secondColor, start, end);
        }

        private static TerraMapClient CreateFleetTerraMapClient(
            out VehicleLocationFeedProvider vehicleLocationFeedProvider)
        {
            vehicleLocationFeedProvider = new VehicleLocationFeedProvider(new VehicleLocationFeedConfiguration());
            var terraMapConfiguration = new TerraMapConfiguration();
            terraMapConfiguration.VehicleLocationProvider = vehicleLocationFeedProvider;

            return new TerraMapClient(terraMapConfiguration);
        }

        private async ValueTask<MarkerClient> CreateMarkerClientAsync()
        {
            await this.webMapRenderer.AddOrUpdateImageAsync(
                new MapImage { Id = CarImageId, Content = CreateImage(secondColor, size: 32), PixelRatio = 1 },
                TestContext.Current.CancellationToken);

            var markerConfiguration = new MarkerConfiguration();
            markerConfiguration.MovementDuration = TimeSpan.FromMilliseconds(500);

            return new MarkerClient(this.webMapRenderer, markerConfiguration);
        }

        private static async ValueTask<(long Version, List<GeofenceAlert> GeofenceAlerts)> ShowVehiclesAsync(
            TerraMapClient terraMapClient,
            MarkerClient markerClient,
            List<Geofence> geofences,
            long? changedAfterVersion)
        {
            var vehicleLocationRequest = new VehicleLocationRequest();
            vehicleLocationRequest.ChangedAfterVersion = changedAfterVersion;

            VehicleLocationUpdate vehicleLocationUpdate =
                await terraMapClient.VehicleLocationClient.RetrieveVehicleLocationsAsync(
                    vehicleLocationRequest,
                    TestContext.Current.CancellationToken);

            List<MarkerAnnotation> markers = vehicleLocationUpdate.VehicleLocations.Select(vehicleLocation =>
                new MarkerAnnotation
                {
                    Id = vehicleLocation.VehicleId,
                    Coordinate = vehicleLocation.Location.Coordinate,
                    ImageId = CarImageId
                }).ToList();

            await markerClient.AddOrModifyMarkersAsync(markers, TestContext.Current.CancellationToken);

            var geofenceAlertRequest = new GeofenceAlertRequest
            {
                Geofences = geofences,
                VehicleLocations = vehicleLocationUpdate.VehicleLocations
            };

            List<GeofenceAlert> geofenceAlerts =
                await terraMapClient.GeofenceAlertClient.TrackVehicleLocationsAsync(
                    geofenceAlertRequest,
                    TestContext.Current.CancellationToken);

            return (vehicleLocationUpdate.Version, geofenceAlerts);
        }

        private static VehicleLocation CreateVehicleLocation(string vehicleId, double longitude)
        {
            return new VehicleLocation
            {
                VehicleId = vehicleId,

                Location = new Location
                {
                    Coordinate = CreateCoordinate(latitude: 0, longitude),
                    RecordedAt = DateTimeOffset.UtcNow
                }
            };
        }

        private static Geofence CreateGeofence(double west, double east)
        {
            return new Geofence
            {
                Id = "zone",

                Area = new Polygon
                {
                    OuterRing =
                    [
                        CreateCoordinate(latitude: -5, longitude: west),
                        CreateCoordinate(latitude: -5, longitude: east),
                        CreateCoordinate(latitude: 5, longitude: east),
                        CreateCoordinate(latitude: 5, longitude: west)
                    ]
                }
            };
        }
    }
}
