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
using TerraMap.Abstractions.VehicleLocations;
using TerraMap.Providers.LocationFeed.Models.Brokers.VehicleLocationFeeds;
using TerraMap.Providers.LocationFeed.Models.Services.Foundations.VehicleLocationFeeds.Exceptions;

namespace TerraMap.Providers.LocationFeed.Tests.Unit.Services.Foundations.VehicleLocationFeeds
{
    public partial class VehicleLocationFeedServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddIfVehicleLocationsAreNullAndLogItAsync()
        {
            // given
            List<VehicleLocation> nullVehicleLocations = null;

            var nullVehicleLocationFeedException =
                new NullVehicleLocationFeedException(
                    message: "Vehicle locations are null.");

            var expectedVehicleLocationFeedValidationException =
                new VehicleLocationFeedValidationException(
                    message: "Vehicle location feed validation error occurred, fix the errors and try again.",
                    innerException: nullVehicleLocationFeedException);

            // when
            ValueTask<List<VehicleLocation>> addVehicleLocationsTask =
                this.vehicleLocationFeedService.AddVehicleLocationsAsync(
                    nullVehicleLocations,
                    TestContext.Current.CancellationToken);

            VehicleLocationFeedValidationException actualVehicleLocationFeedValidationException =
                await Assert.ThrowsAsync<VehicleLocationFeedValidationException>(
                    addVehicleLocationsTask.AsTask);

            // then
            actualVehicleLocationFeedValidationException.Should().BeEquivalentTo(
                expectedVehicleLocationFeedValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedVehicleLocationFeedValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddIfVehicleLocationsAreInvalidAndLogItAsync()
        {
            // given
            const string coordinateMessage =
                "A latitude from -90 to 90 and a longitude from -180 to 180 are required";

            DateTimeOffset time = DateTimeOffset.UtcNow;
            VehicleLocation validLocation = CreateVehicleLocation(GetRandomString(), time);
            VehicleLocation northLocation = CreateVehicleLocation(GetRandomString(), time);
            northLocation.Location.Coordinate.Latitude = 90.1;
            VehicleLocation unknownLocation = CreateVehicleLocation(GetRandomString(), time);
            unknownLocation.Location.Coordinate.Longitude = double.NaN;
            VehicleLocation emptyLocation = new VehicleLocation();

            List<VehicleLocation> invalidVehicleLocations =
            [
                validLocation,
                null,
                emptyLocation,
                CreateVehicleLocation(vehicleId: " ", time),
                northLocation,
                unknownLocation,
                CreateVehicleLocation(GetRandomString(), recordedAt: default)
            ];

            var invalidVehicleLocationFeedException =
                new InvalidVehicleLocationFeedException(
                    message: "Vehicle location is invalid, fix the errors and try again.");

            invalidVehicleLocationFeedException.AddData(key: "[1].VehicleId", values: "Text is required");
            invalidVehicleLocationFeedException.AddData(key: "[1].Coordinate", values: coordinateMessage);
            invalidVehicleLocationFeedException.AddData(key: "[1].RecordedAt", values: "Date is required");
            invalidVehicleLocationFeedException.AddData(key: "[2].VehicleId", values: "Text is required");
            invalidVehicleLocationFeedException.AddData(key: "[2].Coordinate", values: coordinateMessage);
            invalidVehicleLocationFeedException.AddData(key: "[2].RecordedAt", values: "Date is required");
            invalidVehicleLocationFeedException.AddData(key: "[3].VehicleId", values: "Text is required");
            invalidVehicleLocationFeedException.AddData(key: "[4].Coordinate", values: coordinateMessage);
            invalidVehicleLocationFeedException.AddData(key: "[5].Coordinate", values: coordinateMessage);
            invalidVehicleLocationFeedException.AddData(key: "[6].RecordedAt", values: "Date is required");

            var expectedVehicleLocationFeedValidationException =
                new VehicleLocationFeedValidationException(
                    message: "Vehicle location feed validation error occurred, fix the errors and try again.",
                    innerException: invalidVehicleLocationFeedException);

            // when
            ValueTask<List<VehicleLocation>> addVehicleLocationsTask =
                this.vehicleLocationFeedService.AddVehicleLocationsAsync(
                    invalidVehicleLocations,
                    TestContext.Current.CancellationToken);

            VehicleLocationFeedValidationException actualVehicleLocationFeedValidationException =
                await Assert.ThrowsAsync<VehicleLocationFeedValidationException>(
                    addVehicleLocationsTask.AsTask);

            // then
            actualVehicleLocationFeedValidationException.Should().BeEquivalentTo(
                expectedVehicleLocationFeedValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedVehicleLocationFeedValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
