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
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.MapboxOptimizedRoutes
{
    public partial class MapboxOptimizedRouteServiceTests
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

            var mapboxRoute = new MapboxRoute
            {
                Distance = 1200.5,
                Duration = 60.5,
                Geometry = new MapboxGeometry { Coordinates = [[3.4, 6.5], [3.5, 6.6]] },
                Legs = [new MapboxLeg { Distance = 700.5, Duration = 30.5, Steps = [] }]
            };

            var mapboxTripResponse = new MapboxTripResponse
            {
                Code = "Ok",

                Waypoints =
                [
                    new MapboxTripWaypoint { WaypointIndex = 0 },
                    new MapboxTripWaypoint { WaypointIndex = 2 },
                    new MapboxTripWaypoint { WaypointIndex = 1 }
                ],

                Trips = [mapboxRoute]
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

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetTripResponseAsync(
                    RouteProfile.Cycling,
                    "3.4,6.5;-0.0000001,-6.25;3.5,6.6",
                    isRoundTrip,
                    "fr-FR",
                    cancellationToken))
                        .ReturnsAsync(mapboxTripResponse);

            // when
            OptimizedRoute actualOptimizedRoute =
                await this.mapboxOptimizedRouteService.RetrieveOptimizedRouteAsync(
                    inputOptimizedRouteRequest,
                    cancellationToken);

            // then
            actualOptimizedRoute.Should().BeEquivalentTo(
                expectedOptimizedRoute,
                options => options.WithStrictOrdering());

            this.mapboxBrokerMock.Verify(broker =>
                broker.GetTripResponseAsync(
                    RouteProfile.Cycling,
                    "3.4,6.5;-0.0000001,-6.25;3.5,6.6",
                    isRoundTrip,
                    "fr-FR",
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
            var mapboxTripResponse = new MapboxTripResponse { Code = code, Message = GetRandomString() };

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetTripResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                        .ReturnsAsync(mapboxTripResponse);

            // when
            OptimizedRoute actualOptimizedRoute =
                await this.mapboxOptimizedRouteService.RetrieveOptimizedRouteAsync(
                    someOptimizedRouteRequest,
                    TestContext.Current.CancellationToken);

            // then
            actualOptimizedRoute.Should().BeNull();
        }
    }
}
