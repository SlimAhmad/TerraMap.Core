// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geofences;
using TerraMap.Abstractions.VehicleLocations;
using TerraMap.Core.Models.Services.Foundations.GeofencePresences;

namespace TerraMap.Core.Tests.Unit.Services.Processings.GeofenceAlerts
{
    public partial class GeofenceAlertProcessingServiceTests
    {
        [Fact]
        public async Task ShouldTrackVehicleThatEntersGeofenceAsync()
        {
            // given
            VehicleLocation inputVehicleLocation = CreateRandomVehicleLocation();
            Geofence enteredGeofence = CreateAreaGeofence();
            Geofence otherGeofence = CreateAreaGeofence();
            GeofencePresence noGeofencePresence = null;

            GeofenceAlertRequest inputGeofenceAlertRequest =
                CreateGeofenceAlertRequest(inputVehicleLocation, enteredGeofence, otherGeofence);

            GeofenceAlert expectedGeofenceAlert =
                CreateGeofenceAlert(GeofenceAlertType.Entered, enteredGeofence, inputVehicleLocation);

            GeofencePresence expectedGeofencePresence =
                CreateGeofencePresence(inputVehicleLocation, enteredGeofence.Id);

            SetupGeofencePresence(inputVehicleLocation.VehicleId, noGeofencePresence);
            SetupContains(enteredGeofence, isInside: true);
            SetupContains(otherGeofence, isInside: false);

            // when
            List<GeofenceAlert> actualGeofenceAlerts =
                await this.geofenceAlertProcessingService.TrackVehicleLocationsAsync(
                    inputGeofenceAlertRequest,
                    TestContext.Current.CancellationToken);

            // then
            actualGeofenceAlerts.Should().BeEquivalentTo([expectedGeofenceAlert]);
            VerifyRetrieve(inputVehicleLocation.VehicleId, Times.Once());
            VerifyContains(enteredGeofence, inputVehicleLocation);
            VerifyContains(otherGeofence, inputVehicleLocation);
            VerifyTryModify(expectedGeofencePresence, noGeofencePresence, Times.Once());
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldTrackVehicleThatLeavesGeofenceAsync()
        {
            // given
            VehicleLocation inputVehicleLocation = CreateRandomVehicleLocation();
            Geofence leftGeofence = CreateAreaGeofence();

            GeofenceAlertRequest inputGeofenceAlertRequest =
                CreateGeofenceAlertRequest(inputVehicleLocation, leftGeofence);

            GeofencePresence previousGeofencePresence =
                CreatePreviousGeofencePresence(inputVehicleLocation, leftGeofence.Id);

            GeofenceAlert expectedGeofenceAlert =
                CreateGeofenceAlert(GeofenceAlertType.Left, leftGeofence, inputVehicleLocation);

            GeofencePresence expectedGeofencePresence = CreateGeofencePresence(inputVehicleLocation);
            SetupGeofencePresence(inputVehicleLocation.VehicleId, previousGeofencePresence);

            this.geometryBrokerMock.Setup(broker =>
                broker.GetDistanceToPolygonInMetersAsync(
                    leftGeofence.Area,
                    inputVehicleLocation.Location.Coordinate))
                        .ReturnsAsync(inputGeofenceAlertRequest.LeaveMarginInMeters + 1);

            // when
            List<GeofenceAlert> actualGeofenceAlerts =
                await this.geofenceAlertProcessingService.TrackVehicleLocationsAsync(
                    inputGeofenceAlertRequest,
                    TestContext.Current.CancellationToken);

            // then
            actualGeofenceAlerts.Should().BeEquivalentTo([expectedGeofenceAlert]);
            VerifyRetrieve(inputVehicleLocation.VehicleId, Times.Once());

            this.geometryBrokerMock.Verify(broker =>
                broker.GetDistanceToPolygonInMetersAsync(
                    leftGeofence.Area,
                    inputVehicleLocation.Location.Coordinate),
                        Times.Once);

            VerifyTryModify(expectedGeofencePresence, previousGeofencePresence, Times.Once());
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldKeepVehicleInGeofenceWithinLeaveMarginAsync()
        {
            // given
            VehicleLocation inputVehicleLocation = CreateRandomVehicleLocation();
            Geofence geofence = CreateAreaGeofence();

            GeofenceAlertRequest inputGeofenceAlertRequest =
                CreateGeofenceAlertRequest(inputVehicleLocation, geofence);

            GeofencePresence previousGeofencePresence =
                CreatePreviousGeofencePresence(inputVehicleLocation, geofence.Id);

            GeofencePresence expectedGeofencePresence =
                CreateGeofencePresence(inputVehicleLocation, geofence.Id);

            SetupGeofencePresence(inputVehicleLocation.VehicleId, previousGeofencePresence);

            this.geometryBrokerMock.Setup(broker =>
                broker.GetDistanceToPolygonInMetersAsync(
                    geofence.Area,
                    inputVehicleLocation.Location.Coordinate))
                        .ReturnsAsync(inputGeofenceAlertRequest.LeaveMarginInMeters);

            // when
            List<GeofenceAlert> actualGeofenceAlerts =
                await this.geofenceAlertProcessingService.TrackVehicleLocationsAsync(
                    inputGeofenceAlertRequest,
                    TestContext.Current.CancellationToken);

            // then
            actualGeofenceAlerts.Should().BeEmpty();
            VerifyTryModify(expectedGeofencePresence, previousGeofencePresence, Times.Once());
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        public async Task ShouldIgnoreLateVehicleLocationAsync(int secondsLate)
        {
            // given
            VehicleLocation inputVehicleLocation = CreateRandomVehicleLocation();
            Geofence geofence = CreateAreaGeofence();

            GeofenceAlertRequest inputGeofenceAlertRequest =
                CreateGeofenceAlertRequest(inputVehicleLocation, geofence);

            var newerGeofencePresence = new GeofencePresence
            {
                VehicleId = inputVehicleLocation.VehicleId,
                RecordedAt = inputVehicleLocation.Location.RecordedAt.AddSeconds(secondsLate),
                GeofenceIds = []
            };

            SetupGeofencePresence(inputVehicleLocation.VehicleId, newerGeofencePresence);
            SetupContains(geofence, isInside: true);

            // when
            List<GeofenceAlert> actualGeofenceAlerts =
                await this.geofenceAlertProcessingService.TrackVehicleLocationsAsync(
                    inputGeofenceAlertRequest,
                    TestContext.Current.CancellationToken);

            // then
            actualGeofenceAlerts.Should().BeEmpty();
            VerifyRetrieve(inputVehicleLocation.VehicleId, Times.Once());
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldTrackVehicleAgainIfItsGeofencePresenceChangedMeanwhileAsync()
        {
            // given
            VehicleLocation inputVehicleLocation = CreateRandomVehicleLocation();
            Geofence geofence = CreateAreaGeofence();

            GeofenceAlertRequest inputGeofenceAlertRequest =
                CreateGeofenceAlertRequest(inputVehicleLocation, geofence);

            GeofencePresence outdatedGeofencePresence = CreatePreviousGeofencePresence(inputVehicleLocation);

            GeofencePresence previousGeofencePresence =
                CreatePreviousGeofencePresence(inputVehicleLocation, geofence.Id);

            GeofencePresence expectedGeofencePresence =
                CreateGeofencePresence(inputVehicleLocation, geofence.Id);

            SetupGeofencePresence(inputVehicleLocation.VehicleId, previousGeofencePresence);
            SetupContains(geofence, isInside: true);

            this.geofencePresenceServiceMock.SetupSequence(service =>
                service.RetrieveGeofencePresenceByVehicleIdAsync(
                    inputVehicleLocation.VehicleId,
                    It.IsAny<CancellationToken>()))
                        .ReturnsAsync(outdatedGeofencePresence)
                        .ReturnsAsync(previousGeofencePresence);

            // when
            List<GeofenceAlert> actualGeofenceAlerts =
                await this.geofenceAlertProcessingService.TrackVehicleLocationsAsync(
                    inputGeofenceAlertRequest,
                    TestContext.Current.CancellationToken);

            // then
            actualGeofenceAlerts.Should().BeEmpty();
            VerifyRetrieve(inputVehicleLocation.VehicleId, Times.Exactly(2));
            VerifyTryModify(expectedGeofencePresence, outdatedGeofencePresence, Times.Once());
            VerifyTryModify(expectedGeofencePresence, previousGeofencePresence, Times.Once());
        }

        [Theory]
        [InlineData(false, 0, true)]
        [InlineData(false, 1, false)]
        [InlineData(true, 5, true)]
        [InlineData(true, 6, false)]
        public async Task ShouldTrackVehicleAtCircleGeofenceAsync(
            bool isPreviouslyInside,
            double distanceOutsideInMeters,
            bool isExpectedInside)
        {
            // given
            VehicleLocation inputVehicleLocation = CreateRandomVehicleLocation();

            var geofence = new Geofence
            {
                Id = GetRandomString(),
                Center = CreateRandomVehicleLocation().Location.Coordinate,
                RadiusInMeters = GetRandomNumber()
            };

            GeofenceAlertRequest inputGeofenceAlertRequest =
                CreateGeofenceAlertRequest(inputVehicleLocation, geofence);

            inputGeofenceAlertRequest.LeaveMarginInMeters = 5;

            GeofencePresence previousGeofencePresence = CreatePreviousGeofencePresence(
                inputVehicleLocation,
                isPreviouslyInside ? [geofence.Id] : []);

            GeofencePresence expectedGeofencePresence = CreateGeofencePresence(
                inputVehicleLocation,
                isExpectedInside ? [geofence.Id] : []);

            SetupGeofencePresence(inputVehicleLocation.VehicleId, previousGeofencePresence);

            this.geometryBrokerMock.Setup(broker =>
                broker.GetDistanceInMetersAsync(geofence.Center, inputVehicleLocation.Location.Coordinate))
                    .ReturnsAsync(geofence.RadiusInMeters + distanceOutsideInMeters);

            // when
            List<GeofenceAlert> actualGeofenceAlerts =
                await this.geofenceAlertProcessingService.TrackVehicleLocationsAsync(
                    inputGeofenceAlertRequest,
                    TestContext.Current.CancellationToken);

            // then
            actualGeofenceAlerts.Should().HaveCount(isPreviouslyInside == isExpectedInside ? 0 : 1);
            VerifyRetrieve(inputVehicleLocation.VehicleId, Times.Once());

            this.geometryBrokerMock.Verify(broker =>
                broker.GetDistanceInMetersAsync(geofence.Center, inputVehicleLocation.Location.Coordinate),
                    Times.Once);

            VerifyTryModify(expectedGeofencePresence, previousGeofencePresence, Times.Once());
            VerifyNoOtherCalls();
        }
    }
}
