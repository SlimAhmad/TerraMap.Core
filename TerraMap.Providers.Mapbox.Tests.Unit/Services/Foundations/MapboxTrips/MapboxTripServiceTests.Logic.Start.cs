// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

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
        public async Task ShouldStartTripAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            NavigationRequest inputNavigationRequest = CreateNavigationRequest();
            MapboxTrip startedTrip = CreateMapboxTrip(inputNavigationRequest);

            var expectedMapboxTrip = new MapboxTrip
            {
                Request = inputNavigationRequest,
                Coordinates = "3.4,6.5;3.5,6.6"
            };

            var expectedNavigationSession = new NavigationSession
            {
                Id = startedTrip.Id,
                Request = inputNavigationRequest,
                Route = MapboxRouteMappings.MapToRoute(startedTrip.RouteResponse.Routes[0]),
                StartedDate = startedTrip.StartedDate
            };

            this.mapboxTripBrokerMock.Setup(broker =>
                broker.StartTripAsync(It.Is(SameMapboxTripAs(expectedMapboxTrip)), cancellationToken))
                    .ReturnsAsync(startedTrip);

            // when
            NavigationSession actualNavigationSession =
                await this.mapboxTripService.StartTripAsync(inputNavigationRequest, cancellationToken);

            // then
            actualNavigationSession.Should().BeEquivalentTo(expectedNavigationSession);

            this.mapboxTripBrokerMock.Verify(broker =>
                broker.StartTripAsync(It.Is(SameMapboxTripAs(expectedMapboxTrip)), cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
