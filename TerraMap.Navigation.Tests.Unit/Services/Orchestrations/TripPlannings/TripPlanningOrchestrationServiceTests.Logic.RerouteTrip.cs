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
using TerraMap.Abstractions.Routes;
using TerraMap.Navigation.Models.Services.Foundations.Trips;

namespace TerraMap.Navigation.Tests.Unit.Services.Orchestrations.TripPlannings
{
    public partial class TripPlanningOrchestrationServiceTests
    {
        [Theory]
        [InlineData(100, 2)]
        [InlineData(1900, 2)]
        [InlineData(2100, 1)]
        [InlineData(4000, 1)]
        public async Task ShouldRerouteTripAsync(double travelledDistance, int expectedWaypointCount)
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Trip inputTrip = CreateRandomTrip();
            inputTrip.Route = CreateRoute(legCount: 2);
            inputTrip.TravelledDistanceInMeters = travelledDistance;
            inputTrip.RemainingDistanceInMeters = 4000 - travelledDistance;
            Route retrievedRoute = CreateRoute(legCount: 1);
            inputTrip.Request.Vehicle = new RouteVehicle { HeightInMeters = 3.8 };
            RouteRequest actualRouteRequest = null;

            var expectedRouteRequest = new RouteRequest
            {
                Waypoints =
                [
                    inputTrip.Location.Coordinate,
                    .. inputTrip.Request.Waypoints.TakeLast(expectedWaypointCount)
                ],

                Profile = inputTrip.Request.Profile,
                Vehicle = inputTrip.Request.Vehicle,
                Language = inputTrip.Request.Language
            };

            this.routeProcessingServiceMock.Setup(service =>
                service.RetrieveFastestRouteAsync(It.IsAny<RouteRequest>(), cancellationToken))
                    .Callback((RouteRequest routeRequest, CancellationToken _) =>
                        actualRouteRequest = routeRequest)
                            .ReturnsAsync(retrievedRoute);

            this.tripProcessingServiceMock.Setup(service =>
                service.RerouteTripAsync(inputTrip, retrievedRoute, cancellationToken))
                    .ReturnsAsync(inputTrip);

            // when
            Trip actualTrip =
                await this.tripPlanningOrchestrationService.RerouteTripAsync(inputTrip, cancellationToken);

            // then
            actualTrip.Should().BeSameAs(inputTrip);
            actualRouteRequest.Should().BeEquivalentTo(expectedRouteRequest);

            this.routeProcessingServiceMock.Verify(service =>
                service.RetrieveFastestRouteAsync(It.IsAny<RouteRequest>(), cancellationToken),
                    Times.Once);

            this.tripProcessingServiceMock.Verify(service =>
                service.RerouteTripAsync(inputTrip, retrievedRoute, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
