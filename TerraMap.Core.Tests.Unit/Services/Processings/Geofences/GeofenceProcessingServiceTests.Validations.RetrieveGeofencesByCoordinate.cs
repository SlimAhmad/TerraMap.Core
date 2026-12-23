// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geofences;
using TerraMap.Abstractions.Geometries;
using TerraMap.Core.Models.Services.Processings.Geofences.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Processings.Geofences
{
    public partial class GeofenceProcessingServiceTests
    {
        public static TheoryData<Coordinate> InvalidCoordinates()
        {
            return
            [
                null,
                new Coordinate { Latitude = 90.1 },
                new Coordinate { Latitude = double.NaN },
                new Coordinate { Longitude = -180.1 }
            ];
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveByCoordinateIfGeofencesAreInvalidAndLogItAsync()
        {
            // given
            List<Geofence> invalidGeofences = [null];
            Coordinate someCoordinate = CreateRandomCoordinate();

            var invalidGeofenceException =
                new InvalidGeofenceException(
                    message: "Geofences are invalid, fix the errors and try again.");

            invalidGeofenceException.AddData(
                key: "geofences",
                values: "Every geofence needs either an area with 3 coordinates or a center and a radius");

            var expectedGeofenceProcessingValidationException =
                new GeofenceProcessingValidationException(
                    message: "Geofence processing validation error occurred, fix the errors and try again.",
                    innerException: invalidGeofenceException);

            // when
            ValueTask<List<Geofence>> retrieveGeofencesTask =
                this.geofenceProcessingService.RetrieveGeofencesByCoordinateAsync(
                    invalidGeofences,
                    someCoordinate,
                    TestContext.Current.CancellationToken);

            GeofenceProcessingValidationException actualGeofenceProcessingValidationException =
                await Assert.ThrowsAsync<GeofenceProcessingValidationException>(
                    retrieveGeofencesTask.AsTask);

            // then
            actualGeofenceProcessingValidationException.Should().BeEquivalentTo(
                expectedGeofenceProcessingValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedGeofenceProcessingValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(InvalidCoordinates))]
        public async Task ShouldThrowValidationExceptionOnRetrieveByCoordinateIfCoordinateIsInvalidAndLogItAsync(
            Coordinate invalidCoordinate)
        {
            // given
            List<Geofence> someGeofences = [CreateAreaGeofence()];

            var invalidGeofenceException =
                new InvalidGeofenceException(
                    message: "Geofences are invalid, fix the errors and try again.");

            invalidGeofenceException.AddData(
                key: "coordinate",
                values: "A coordinate with latitude between -90 and 90 and longitude between -180 and 180 is required");

            var expectedGeofenceProcessingValidationException =
                new GeofenceProcessingValidationException(
                    message: "Geofence processing validation error occurred, fix the errors and try again.",
                    innerException: invalidGeofenceException);

            // when
            ValueTask<List<Geofence>> retrieveGeofencesTask =
                this.geofenceProcessingService.RetrieveGeofencesByCoordinateAsync(
                    someGeofences,
                    invalidCoordinate,
                    TestContext.Current.CancellationToken);

            GeofenceProcessingValidationException actualGeofenceProcessingValidationException =
                await Assert.ThrowsAsync<GeofenceProcessingValidationException>(
                    retrieveGeofencesTask.AsTask);

            // then
            actualGeofenceProcessingValidationException.Should().BeEquivalentTo(
                expectedGeofenceProcessingValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedGeofenceProcessingValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
