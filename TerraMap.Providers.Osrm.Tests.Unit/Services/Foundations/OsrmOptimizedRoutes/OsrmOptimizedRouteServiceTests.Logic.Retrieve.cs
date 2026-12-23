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
using TerraMap.Abstractions.OptimizedRoutes;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Osrm.Models.Brokers.Osrms;

namespace TerraMap.Providers.Osrm.Tests.Unit.Services.Foundations.OsrmOptimizedRoutes
{
    public partial class OsrmOptimizedRouteServiceTests
    {
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task ShouldRetrieveOptimizedRouteAsync(bool isRoundTrip)
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            OptimizedRouteRequest inputOptimizedRouteRequest = CreateOptimizedRouteRequest();
            inputOptimizedRouteRequest.IsRoundTrip = isRoundTrip;
            var start = new Coordinate { Latitude = 6.5, Longitude = 3.4 };
            var end = new Coordinate { Latitude = 6.6, Longitude = 3.5 };

            var osrmRoute = new OsrmRoute
            {
                Distance = 1200.5,
                Duration = 60.5,
                Geometry = new OsrmGeometry { Coordinates = [[3.4, 6.5], [3.5, 6.6]] },
                Legs = [new OsrmLeg { Distance = 700.5, Duration = 30.5, Steps = [] }]
            };

            var osrmTripResponse = new OsrmTripResponse
            {
                Code = "Ok",

                Waypoints =
                [
                    new OsrmTripWaypoint { WaypointIndex = 0 },
                    new OsrmTripWaypoint { WaypointIndex = 2 },
                    new OsrmTripWaypoint { WaypointIndex = 1 }
                ],

                Trips = [osrmRoute]
            };

            var expectedLeg = new RouteLeg
            {
                DistanceInMeters = 700.5,
                Duration = TimeSpan.FromSeconds(30.5),
                Steps = []
            };

            var expectedOptimizedRoute = new OptimizedRoute
            {
                StopIndexes = [0, 2, 1],

                Route = new Route
                {
                    Path = new LineString { Coordinates = [start, end] },
                    DistanceInMeters = 1200.5,
                    Duration = TimeSpan.FromSeconds(60.5),
                    Legs = [expectedLeg]
                }
            };

            this.osrmBrokerMock.Setup(broker =>
                broker.GetTripResponseAsync(
                    RouteProfile.Cycling,
                    "3.4,6.5;-0.0000001,-6.25;3.5,6.6",
                    isRoundTrip,
                    cancellationToken))
                        .ReturnsAsync(osrmTripResponse);

            // when
            OptimizedRoute actualOptimizedRoute =
                await this.osrmOptimizedRouteService.RetrieveOptimizedRouteAsync(
                    inputOptimizedRouteRequest,
                    cancellationToken);

            // then
            actualOptimizedRoute.Should().BeEquivalentTo(
                expectedOptimizedRoute,
                options => options.WithStrictOrdering());

            this.osrmBrokerMock.Verify(broker =>
                broker.GetTripResponseAsync(
                    RouteProfile.Cycling,
                    "3.4,6.5;-0.0000001,-6.25;3.5,6.6",
                    isRoundTrip,
                    cancellationToken),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData("NoTrips")]
        [InlineData("NoRoute")]
        [InlineData("NoSegment")]
        public async Task ShouldRetrieveNoOptimizedRouteIfServerFindsNoneAsync(string code)
        {
            // given
            OptimizedRouteRequest someOptimizedRouteRequest = CreateOptimizedRouteRequest();
            var osrmTripResponse = new OsrmTripResponse { Code = code, Message = GetRandomString() };

            this.osrmBrokerMock.Setup(broker =>
                broker.GetTripResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<CancellationToken>()))
                        .ReturnsAsync(osrmTripResponse);

            // when
            OptimizedRoute actualOptimizedRoute =
                await this.osrmOptimizedRouteService.RetrieveOptimizedRouteAsync(
                    someOptimizedRouteRequest,
                    TestContext.Current.CancellationToken);

            // then
            actualOptimizedRoute.Should().BeNull();
        }
    }
}
