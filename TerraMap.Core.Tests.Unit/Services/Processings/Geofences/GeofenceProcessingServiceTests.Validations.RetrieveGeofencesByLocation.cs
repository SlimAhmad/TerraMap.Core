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
using TerraMap.Abstractions.Locations;
using TerraMap.Core.Models.Services.Processings.Geofences.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Processings.Geofences
{
    public partial class GeofenceProcessingServiceTests
    {
        public static TheoryData<Geofence> InvalidGeofences()
        {
            var center = new Coordinate { Latitude = 6.5, Longitude = 3.4 };
            Polygon area = CreatePolygon();
            var flatArea = new Polygon();
            flatArea.OuterRing = [center, center];

            return
            [
                null,
                new Geofence(),
                new Geofence { Center = center },
                new Geofence { Center = center, RadiusInMeters = double.NaN },
                new Geofence { Area = new Polygon() },
                new Geofence { Area = flatArea },
                new Geofence { Area = area, Center = center, RadiusInMeters = 10 }
            ];
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveByLocationIfGeofencesAreNullAndLogItAsync()
        {
            // given
            List<Geofence> nullGeofences = null;
            LocationRequest someLocationRequest = CreateRandomLocationRequest();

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
                this.geofenceProcessingService.RetrieveGeofencesByLocationAsync(
                    nullGeofences,
                    someLocationRequest,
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
        [MemberData(nameof(InvalidGeofences))]
        public async Task ShouldThrowValidationExceptionOnRetrieveByLocationIfGeofenceIsInvalidAndLogItAsync(
            Geofence invalidGeofence)
        {
            // given
            List<Geofence> invalidGeofences = [CreateAreaGeofence(), invalidGeofence];
            LocationRequest someLocationRequest = CreateRandomLocationRequest();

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
                this.geofenceProcessingService.RetrieveGeofencesByLocationAsync(
                    invalidGeofences,
                    someLocationRequest,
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
