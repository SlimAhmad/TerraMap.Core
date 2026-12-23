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
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.Routes;
using TerraMap.Navigation.Models.Services.Foundations.Trips;
using TerraMap.Navigation.Models.Services.Foundations.Trips.Exceptions;

namespace TerraMap.Navigation.Tests.Unit.Services.Foundations.Trips
{
    public partial class TripServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveByIdIfTripIsNotFoundAndLogItAsync()
        {
            // given
            Guid someTripId = Guid.NewGuid();
            Trip noTrip = null;

            var notFoundTripException =
                new NotFoundTripException(
                    message: $"Could not find a running trip with id: {someTripId}.");

            var expectedTripValidationException =
                new TripValidationException(
                    message: "Trip validation error occurred, fix the errors and try again.",
                    innerException: notFoundTripException);

            this.tripStorageBrokerMock.Setup(broker =>
                broker.SelectTripByIdAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<CancellationToken>()))
                    .ReturnsAsync(noTrip);

            // when
            ValueTask<Trip> retrieveTripByIdTask =
                this.tripService.RetrieveTripByIdAsync(
                    someTripId,
                    TestContext.Current.CancellationToken);

            TripValidationException actualTripValidationException =
                await Assert.ThrowsAsync<TripValidationException>(
                    retrieveTripByIdTask.AsTask);

            // then
            actualTripValidationException.Should().BeEquivalentTo(
                expectedTripValidationException);

            this.tripStorageBrokerMock.Verify(broker =>
                broker.SelectTripByIdAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTripValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
