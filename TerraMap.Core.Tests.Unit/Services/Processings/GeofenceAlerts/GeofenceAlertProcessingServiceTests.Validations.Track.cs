// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geofences;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.VehicleLocations;
using TerraMap.Core.Models.Services.Processings.GeofenceAlerts.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Processings.GeofenceAlerts
{
    public partial class GeofenceAlertProcessingServiceTests
    {
        public static TheoryData<List<Geofence>> InvalidGeofences()
        {
            Geofence geofence = CreateAreaGeofence();
            Geofence namelessGeofence = CreateAreaGeofence();
            namelessGeofence.Id = " ";
            Geofence flatGeofence = CreateAreaGeofence();
            flatGeofence.Area.OuterRing.RemoveAt(0);

            return new TheoryData<List<Geofence>>
            {
                null,
                new List<Geofence> { null },
                new List<Geofence> { namelessGeofence },
                new List<Geofence> { flatGeofence },
                new List<Geofence> { geofence, geofence },
                new List<Geofence> { new Geofence { Id = GetRandomString(), Center = new Coordinate() } }
            };
        }

        public static TheoryData<List<VehicleLocation>> InvalidVehicleLocations()
        {
            VehicleLocation namelessVehicleLocation = CreateRandomVehicleLocation();
            namelessVehicleLocation.VehicleId = " ";
            VehicleLocation timelessVehicleLocation = CreateRandomVehicleLocation();
            timelessVehicleLocation.Location.RecordedAt = default;
            VehicleLocation outsideVehicleLocation = CreateRandomVehicleLocation();
            outsideVehicleLocation.Location.Coordinate.Latitude = 91;

            return new TheoryData<List<VehicleLocation>>
            {
                null,
                new List<VehicleLocation> { null },
                new List<VehicleLocation> { new VehicleLocation { VehicleId = GetRandomString() } },
                new List<VehicleLocation> { namelessVehicleLocation },
                new List<VehicleLocation> { timelessVehicleLocation },
                new List<VehicleLocation> { outsideVehicleLocation }
            };
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnTrackIfGeofenceAlertRequestIsNullAndLogItAsync()
        {
            // given
            GeofenceAlertRequest nullGeofenceAlertRequest = null;

            var nullGeofenceAlertRequestException =
                new NullGeofenceAlertRequestException(message: "Geofence alert request is null.");

            var expectedGeofenceAlertProcessingValidationException =
                new GeofenceAlertProcessingValidationException(
                    message: "Geofence alert processing validation error occurred, fix the errors and try again.",
                    innerException: nullGeofenceAlertRequestException);

            // when
            ValueTask<List<GeofenceAlert>> trackTask =
                this.geofenceAlertProcessingService.TrackVehicleLocationsAsync(
                    nullGeofenceAlertRequest,
                    TestContext.Current.CancellationToken);

            GeofenceAlertProcessingValidationException actualException =
                await Assert.ThrowsAsync<GeofenceAlertProcessingValidationException>(trackTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedGeofenceAlertProcessingValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedGeofenceAlertProcessingValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(InvalidGeofences))]
        public async Task ShouldThrowValidationExceptionOnTrackIfGeofencesAreInvalidAndLogItAsync(
            List<Geofence> invalidGeofences)
        {
            // given
            VehicleLocation someVehicleLocation = CreateRandomVehicleLocation();
            SetupGeofencePresence(someVehicleLocation.VehicleId, geofencePresence: null);

            GeofenceAlertRequest invalidGeofenceAlertRequest =
                CreateGeofenceAlertRequest(someVehicleLocation, CreateAreaGeofence());

            invalidGeofenceAlertRequest.Geofences = invalidGeofences;

            var invalidGeofenceAlertRequestException =
                new InvalidGeofenceAlertRequestException(
                    message: "Geofence alert request is invalid, fix the errors and try again.");

            invalidGeofenceAlertRequestException.AddData(
                key: nameof(GeofenceAlertRequest.Geofences),
                values: "Every geofence needs its own id, and either an area with 3 coordinates " +
                    "or a center and a radius");

            var expectedGeofenceAlertProcessingValidationException =
                new GeofenceAlertProcessingValidationException(
                    message: "Geofence alert processing validation error occurred, fix the errors and try again.",
                    innerException: invalidGeofenceAlertRequestException);

            // when
            ValueTask<List<GeofenceAlert>> trackTask =
                this.geofenceAlertProcessingService.TrackVehicleLocationsAsync(
                    invalidGeofenceAlertRequest,
                    TestContext.Current.CancellationToken);

            GeofenceAlertProcessingValidationException actualException =
                await Assert.ThrowsAsync<GeofenceAlertProcessingValidationException>(trackTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedGeofenceAlertProcessingValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedGeofenceAlertProcessingValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(InvalidVehicleLocations))]
        public async Task ShouldThrowValidationExceptionOnTrackIfVehicleLocationsAreInvalidAndLogItAsync(
            List<VehicleLocation> invalidVehicleLocations)
        {
            // given
            VehicleLocation someVehicleLocation = CreateRandomVehicleLocation();
            SetupGeofencePresence(someVehicleLocation.VehicleId, geofencePresence: null);

            GeofenceAlertRequest invalidGeofenceAlertRequest =
                CreateGeofenceAlertRequest(someVehicleLocation, CreateAreaGeofence());

            invalidGeofenceAlertRequest.VehicleLocations = invalidVehicleLocations;

            var invalidGeofenceAlertRequestException =
                new InvalidGeofenceAlertRequestException(
                    message: "Geofence alert request is invalid, fix the errors and try again.");

            invalidGeofenceAlertRequestException.AddData(
                key: nameof(GeofenceAlertRequest.VehicleLocations),
                values: "Every vehicle location needs a vehicle id, the time it was recorded at, and a " +
                    "coordinate with latitude between -90 and 90 and longitude between -180 and 180");

            var expectedGeofenceAlertProcessingValidationException =
                new GeofenceAlertProcessingValidationException(
                    message: "Geofence alert processing validation error occurred, fix the errors and try again.",
                    innerException: invalidGeofenceAlertRequestException);

            // when
            ValueTask<List<GeofenceAlert>> trackTask =
                this.geofenceAlertProcessingService.TrackVehicleLocationsAsync(
                    invalidGeofenceAlertRequest,
                    TestContext.Current.CancellationToken);

            GeofenceAlertProcessingValidationException actualException =
                await Assert.ThrowsAsync<GeofenceAlertProcessingValidationException>(trackTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedGeofenceAlertProcessingValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedGeofenceAlertProcessingValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(double.NaN)]
        [InlineData(double.PositiveInfinity)]
        public async Task ShouldThrowValidationExceptionOnTrackIfLeaveMarginIsInvalidAndLogItAsync(
            double invalidLeaveMargin)
        {
            // given
            VehicleLocation someVehicleLocation = CreateRandomVehicleLocation();
            SetupGeofencePresence(someVehicleLocation.VehicleId, geofencePresence: null);

            GeofenceAlertRequest invalidGeofenceAlertRequest =
                CreateGeofenceAlertRequest(someVehicleLocation, CreateAreaGeofence());

            invalidGeofenceAlertRequest.LeaveMarginInMeters = invalidLeaveMargin;

            var invalidGeofenceAlertRequestException =
                new InvalidGeofenceAlertRequestException(
                    message: "Geofence alert request is invalid, fix the errors and try again.");

            invalidGeofenceAlertRequestException.AddData(
                key: nameof(GeofenceAlertRequest.LeaveMarginInMeters),
                values: "Value can't be below 0");

            var expectedGeofenceAlertProcessingValidationException =
                new GeofenceAlertProcessingValidationException(
                    message: "Geofence alert processing validation error occurred, fix the errors and try again.",
                    innerException: invalidGeofenceAlertRequestException);

            // when
            ValueTask<List<GeofenceAlert>> trackTask =
                this.geofenceAlertProcessingService.TrackVehicleLocationsAsync(
                    invalidGeofenceAlertRequest,
                    TestContext.Current.CancellationToken);

            GeofenceAlertProcessingValidationException actualException =
                await Assert.ThrowsAsync<GeofenceAlertProcessingValidationException>(trackTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedGeofenceAlertProcessingValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedGeofenceAlertProcessingValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
