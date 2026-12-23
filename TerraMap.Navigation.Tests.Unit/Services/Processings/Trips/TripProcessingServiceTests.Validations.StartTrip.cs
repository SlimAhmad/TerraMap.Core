// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Routes;
using TerraMap.Navigation.Models.Services.Foundations.Trips;
using TerraMap.Navigation.Models.Services.Processings.Trips.Exceptions;

namespace TerraMap.Navigation.Tests.Unit.Services.Processings.Trips
{
    public partial class TripProcessingServiceTests
    {
        public static TheoryData<Route> InvalidRoutes()
        {
            var emptyRoute = new Route();
            emptyRoute.Path = new LineString();

            return new TheoryData<Route> { null, new Route(), emptyRoute };
        }

        [Theory]
        [MemberData(nameof(InvalidRoutes))]
        public async Task ShouldThrowValidationExceptionOnStartIfTripIsInvalidAndLogItAsync(Route invalidRoute)
        {
            // given
            Trip invalidTrip = CreateRandomTrip();
            invalidTrip.Route = invalidRoute;

            var invalidTripProcessingException =
                new InvalidTripProcessingException(message: "Trip needs a route with a path.");

            var expectedTripProcessingValidationException =
                new TripProcessingValidationException(
                    message: "Trip processing validation error occurred, fix the errors and try again.",
                    innerException: invalidTripProcessingException);

            // when
            ValueTask<Trip> startTripTask =
                this.tripProcessingService.StartTripAsync(
                    invalidTrip,
                    TestContext.Current.CancellationToken);

            TripProcessingValidationException actualTripProcessingValidationException =
                await Assert.ThrowsAsync<TripProcessingValidationException>(
                    startTripTask.AsTask);

            // then
            actualTripProcessingValidationException.Should().BeEquivalentTo(
                expectedTripProcessingValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTripProcessingValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
