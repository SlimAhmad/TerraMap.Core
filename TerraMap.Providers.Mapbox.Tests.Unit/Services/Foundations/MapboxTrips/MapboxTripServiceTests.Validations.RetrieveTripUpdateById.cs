// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxTrips;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxTrips.Exceptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.MapboxTrips
{
    public partial class MapboxTripServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveUpdateByIdIfTripIdIsInvalidAndLogItAsync()
        {
            // given
            Guid invalidTripId = Guid.Empty;

            var invalidMapboxTripException =
                new InvalidMapboxTripException(
                    message: "Mapbox trip is invalid, fix the errors and try again.");

            invalidMapboxTripException.AddData(
                key: nameof(MapboxTrip.Id),
                values: "Id is required");

            var expectedMapboxTripValidationException =
                new MapboxTripValidationException(
                    message: "Mapbox trip validation error occurred, fix the errors and try again.",
                    innerException: invalidMapboxTripException);

            // when
            ValueTask<MapboxTripUpdate> retrieveTripUpdateTask =
                this.mapboxTripService.RetrieveTripUpdateByIdAsync(
                    invalidTripId,
                    TestContext.Current.CancellationToken);

            MapboxTripValidationException actualMapboxTripValidationException =
                await Assert.ThrowsAsync<MapboxTripValidationException>(
                    retrieveTripUpdateTask.AsTask);

            // then
            actualMapboxTripValidationException.Should().BeEquivalentTo(
                expectedMapboxTripValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxTripValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveUpdateByIdIfTripIsNotFoundAndLogItAsync()
        {
            // given
            Guid someTripId = Guid.NewGuid();
            MapboxTripProgress noMapboxTripProgress = null;

            var notFoundMapboxTripException =
                new NotFoundMapboxTripException(
                    message: $"Mapbox trip with id {someTripId} isn't running.");

            var expectedMapboxTripValidationException =
                new MapboxTripValidationException(
                    message: "Mapbox trip validation error occurred, fix the errors and try again.",
                    innerException: notFoundMapboxTripException);

            this.mapboxTripBrokerMock.Setup(broker =>
                broker.GetTripProgressByIdAsync(someTripId, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(noMapboxTripProgress);

            // when
            ValueTask<MapboxTripUpdate> retrieveTripUpdateTask =
                this.mapboxTripService.RetrieveTripUpdateByIdAsync(
                    someTripId,
                    TestContext.Current.CancellationToken);

            MapboxTripValidationException actualMapboxTripValidationException =
                await Assert.ThrowsAsync<MapboxTripValidationException>(
                    retrieveTripUpdateTask.AsTask);

            // then
            actualMapboxTripValidationException.Should().BeEquivalentTo(
                expectedMapboxTripValidationException);

            this.mapboxTripBrokerMock.Verify(broker =>
                broker.GetTripProgressByIdAsync(someTripId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxTripValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
