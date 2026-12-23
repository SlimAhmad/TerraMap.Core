// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxTrips.Exceptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.MapboxTrips
{
    public partial class MapboxTripServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnStartIfNavigationRequestIsNullAndLogItAsync()
        {
            // given
            NavigationRequest nullNavigationRequest = null;

            var nullMapboxTripRequestException =
                new NullMapboxTripRequestException(message: "Mapbox trip request is null.");

            var expectedMapboxTripValidationException =
                new MapboxTripValidationException(
                    message: "Mapbox trip validation error occurred, fix the errors and try again.",
                    innerException: nullMapboxTripRequestException);

            // when
            ValueTask<NavigationSession> startTripTask =
                this.mapboxTripService.StartTripAsync(
                    nullNavigationRequest,
                    TestContext.Current.CancellationToken);

            MapboxTripValidationException actualMapboxTripValidationException =
                await Assert.ThrowsAsync<MapboxTripValidationException>(
                    startTripTask.AsTask);

            // then
            actualMapboxTripValidationException.Should().BeEquivalentTo(
                expectedMapboxTripValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxTripValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}