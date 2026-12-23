// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.MapboxTrips
{
    public partial class MapboxTripServiceTests
    {
        [Fact]
        public async Task ShouldStopTripByIdAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            MapboxTrip stoppedTrip = CreateMapboxTrip(CreateNavigationRequest());
            Guid inputTripId = stoppedTrip.Id;

            var expectedNavigationSession = new NavigationSession
            {
                Id = inputTripId,
                Request = stoppedTrip.Request,
                Route = MapboxRouteMappings.MapToRoute(stoppedTrip.RouteResponse.Routes[0]),
                StartedDate = stoppedTrip.StartedDate
            };

            this.mapboxTripBrokerMock.Setup(broker =>
                broker.StopTripByIdAsync(inputTripId, cancellationToken))
                    .ReturnsAsync(stoppedTrip);

            // when
            NavigationSession actualNavigationSession =
                await this.mapboxTripService.StopTripByIdAsync(inputTripId, cancellationToken);

            // then
            actualNavigationSession.Should().BeEquivalentTo(expectedNavigationSession);

            this.mapboxTripBrokerMock.Verify(broker =>
                broker.StopTripByIdAsync(inputTripId, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
