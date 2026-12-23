// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.Routes;
using Tynamix.ObjectFiller;

namespace TerraMap.Core.Tests.Unit.Services.Orchestrations.NavigationSessions
{
    public partial class NavigationOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveNavigationRouteAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            NavigationRequest inputNavigationRequest = CreateRandomNavigationRequest();
            var location = new Location();
            location.Coordinate = new Coordinate { Latitude = 6.4, Longitude = 3.3 };
            Route retrievedRoute = new Filler<Route>().Create();
            inputNavigationRequest.Vehicle = new RouteVehicle { HeightInMeters = 3.8 };
            RouteRequest actualRouteRequest = null;

            var expectedRouteRequest = new RouteRequest
            {
                Waypoints = [location.Coordinate, .. inputNavigationRequest.Waypoints],
                Profile = inputNavigationRequest.Profile,
                Vehicle = inputNavigationRequest.Vehicle,
                Language = inputNavigationRequest.Language
            };

            this.locationProcessingServiceMock.Setup(service =>
                service.RetrieveLocationAsync(It.IsAny<LocationRequest>(), cancellationToken))
                    .ReturnsAsync(location);

            this.routeProcessingServiceMock.Setup(service =>
                service.RetrieveFastestRouteAsync(It.IsAny<RouteRequest>(), cancellationToken))
                    .Callback((RouteRequest routeRequest, CancellationToken _) =>
                        actualRouteRequest = routeRequest)
                            .ReturnsAsync(retrievedRoute);

            // when
            Route actualRoute =
                await this.navigationOrchestrationService.RetrieveNavigationRouteAsync(
                    inputNavigationRequest,
                    cancellationToken);

            // then
            actualRoute.Should().BeSameAs(retrievedRoute);
            actualRouteRequest.Should().BeEquivalentTo(expectedRouteRequest);

            this.locationProcessingServiceMock.Verify(service =>
                service.RetrieveLocationAsync(It.IsAny<LocationRequest>(), cancellationToken),
                    Times.Once);

            this.routeProcessingServiceMock.Verify(service =>
                service.RetrieveFastestRouteAsync(It.IsAny<RouteRequest>(), cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
