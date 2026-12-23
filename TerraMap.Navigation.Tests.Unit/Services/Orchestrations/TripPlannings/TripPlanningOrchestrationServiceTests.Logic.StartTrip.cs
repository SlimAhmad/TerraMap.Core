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
        [InlineData(false)]
        [InlineData(true)]
        public async Task ShouldStartTripAsync(bool isRouteGiven)
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Trip inputTrip = CreateRandomTrip();
            Route appRoute = isRouteGiven ? CreateRoute(legCount: 2) : null;
            Route expectedRoute = appRoute ?? CreateRoute(legCount: 2);
            inputTrip.Request.Route = appRoute;
            inputTrip.Request.Vehicle = new RouteVehicle { HeightInMeters = 3.8 };
            RouteRequest actualRouteRequest = null;

            var expectedRouteRequest = new RouteRequest
            {
                Waypoints = [inputTrip.Location.Coordinate, .. inputTrip.Request.Waypoints],
                Profile = inputTrip.Request.Profile,
                Vehicle = inputTrip.Request.Vehicle,
                Language = inputTrip.Request.Language
            };

            this.routeProcessingServiceMock.Setup(service =>
                service.RetrieveFastestRouteAsync(It.IsAny<RouteRequest>(), cancellationToken))
                    .Callback((RouteRequest routeRequest, CancellationToken _) =>
                        actualRouteRequest = routeRequest)
                            .ReturnsAsync(expectedRoute);

            this.tripProcessingServiceMock.Setup(service =>
                service.StartTripAsync(inputTrip, cancellationToken))
                    .ReturnsAsync(inputTrip);

            // when
            Trip actualTrip =
                await this.tripPlanningOrchestrationService.StartTripAsync(inputTrip, cancellationToken);

            // then
            actualTrip.Route.Should().BeSameAs(expectedRoute);
            actualRouteRequest.Should().BeEquivalentTo(isRouteGiven ? null : expectedRouteRequest);

            this.routeProcessingServiceMock.Verify(service =>
                service.RetrieveFastestRouteAsync(It.IsAny<RouteRequest>(), cancellationToken),
                    isRouteGiven ? Times.Never : Times.Once);

            this.tripProcessingServiceMock.Verify(service =>
                service.StartTripAsync(inputTrip, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
