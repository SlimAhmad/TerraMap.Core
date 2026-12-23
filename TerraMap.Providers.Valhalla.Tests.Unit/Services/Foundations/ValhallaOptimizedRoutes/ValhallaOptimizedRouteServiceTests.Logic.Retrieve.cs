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
using TerraMap.Providers.Valhalla.Models.Brokers.Valhallas;

namespace TerraMap.Providers.Valhalla.Tests.Unit.Services.Foundations.ValhallaOptimizedRoutes
{
    public partial class ValhallaOptimizedRouteServiceTests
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

            var valhallaRoute = new ValhallaRoute
            {
                Distance = 1200.5,
                Duration = 60.5,
                Geometry = new ValhallaGeometry { Coordinates = [[3.4, 6.5], [3.5, 6.6]] },
                Legs = [new ValhallaLeg { Distance = 700.5, Duration = 30.5, Steps = [] }]
            };

            var valhallaTripResponse = new ValhallaTripResponse
            {
                Code = "Ok",

                Waypoints =
                [
                    new ValhallaTripWaypoint { WaypointIndex = 0 },
                    new ValhallaTripWaypoint { WaypointIndex = 2 },
                    new ValhallaTripWaypoint { WaypointIndex = 1 }
                ],

                Routes = [valhallaRoute]
            };

            var expectedValhallaRouteRequest = new ValhallaRouteRequest
            {
                Locations =
                [
                    new ValhallaLocation { Lat = 6.5, Lon = 3.4 },
                    new ValhallaLocation { Lat = -6.25, Lon = -0.0000001 },
                    new ValhallaLocation { Lat = 6.6, Lon = 3.5 }
                ],

                Costing = "bicycle",
                Language = "fr-FR",
                Format = "osrm",
                ShapeFormat = "geojson"
            };

            if (isRoundTrip)
            {
                expectedValhallaRouteRequest.Locations.Add(new ValhallaLocation { Lat = 6.5, Lon = 3.4 });
                valhallaTripResponse.Waypoints.Add(new ValhallaTripWaypoint { WaypointIndex = 3 });
            }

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

            this.valhallaBrokerMock.Setup(broker =>
                broker.PostTripRequestAsync(
                    It.Is(SameValhallaRouteRequestAs(expectedValhallaRouteRequest)),
                    cancellationToken))
                        .ReturnsAsync(valhallaTripResponse);

            // when
            OptimizedRoute actualOptimizedRoute =
                await this.valhallaOptimizedRouteService.RetrieveOptimizedRouteAsync(
                    inputOptimizedRouteRequest,
                    cancellationToken);

            // then
            actualOptimizedRoute.Should().BeEquivalentTo(
                expectedOptimizedRoute,
                options => options.WithStrictOrdering());

            this.valhallaBrokerMock.Verify(broker =>
                broker.PostTripRequestAsync(
                    It.Is(SameValhallaRouteRequestAs(expectedValhallaRouteRequest)),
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
            var valhallaTripResponse = new ValhallaTripResponse { Code = code, Message = GetRandomString() };

            this.valhallaBrokerMock.Setup(broker =>
                broker.PostTripRequestAsync(
                    It.IsAny<ValhallaRouteRequest>(),
                    It.IsAny<CancellationToken>()))
                        .ReturnsAsync(valhallaTripResponse);

            // when
            OptimizedRoute actualOptimizedRoute =
                await this.valhallaOptimizedRouteService.RetrieveOptimizedRouteAsync(
                    someOptimizedRouteRequest,
                    TestContext.Current.CancellationToken);

            // then
            actualOptimizedRoute.Should().BeNull();
        }
    }
}
