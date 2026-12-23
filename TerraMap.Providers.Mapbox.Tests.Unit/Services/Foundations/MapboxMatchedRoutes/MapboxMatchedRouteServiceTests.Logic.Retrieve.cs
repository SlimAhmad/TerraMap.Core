// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.MatchedRoutes;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.MapboxMatchedRoutes
{
    public partial class MapboxMatchedRouteServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveMatchedRoutesAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            DateTimeOffset time = DateTimeOffset.FromUnixTimeSeconds(1700000000);

            var inputMatchedRouteRequest = new MatchedRouteRequest
            {
                Points =
                [
                    CreateTracePoint(time, accuracyInMeters: 7.5),
                    CreateTracePoint(time.AddSeconds(10), accuracyInMeters: null),
                    CreateTracePoint(time.AddSeconds(20), accuracyInMeters: 12)
                ],

                Profile = RouteProfile.Cycling
            };

            var firstMapboxMatching = new MapboxMatching
            {
                Confidence = 0.75,
                Distance = 1200.5,
                Duration = 60.5,
                Geometry = new MapboxGeometry { Coordinates = [[3.4, 6.5], [3.41, 6.51]] }
            };

            var secondMapboxMatching = new MapboxMatching
            {
                Geometry = new MapboxGeometry { Coordinates = [[3.41, 6.51]] }
            };

            var mapboxMatchResponse = new MapboxMatchResponse
            {
                Code = "Ok",
                Matchings = [firstMapboxMatching, secondMapboxMatching],
                Tracepoints =
                [
                    new MapboxTracepoint { MatchingsIndex = 0, Location = [3.4, 6.5], Name = "Marina Road" },
                    null,
                    new MapboxTracepoint { MatchingsIndex = 1, Location = [3.41, 6.51], Name = "" }
                ]
            };

            var start = new Coordinate { Latitude = 6.5, Longitude = 3.4 };
            var end = new Coordinate { Latitude = 6.51, Longitude = 3.41 };

            var expectedFirstRoute = new MatchedRoute
            {
                Path = new LineString { Coordinates = [start, end] },
                DistanceInMeters = 1200.5,
                Duration = TimeSpan.FromSeconds(60.5),
                Confidence = 0.75,
                Points = [new MatchedPoint { TraceIndex = 0, Coordinate = start, RoadName = "Marina Road" }]
            };

            var expectedSecondRoute = new MatchedRoute
            {
                Path = new LineString { Coordinates = [end] },
                Confidence = 0,
                Points = [new MatchedPoint { TraceIndex = 2, Coordinate = end }]
            };

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetMatchResponseAsync(
                    RouteProfile.Cycling,
                    "3.4,6.5;3.4,6.5;3.4,6.5",
                    "1700000000;1700000010;1700000020",
                    "7.5;5;12",
                    cancellationToken))
                        .ReturnsAsync(mapboxMatchResponse);

            // when
            List<MatchedRoute> actualMatchedRoutes =
                await this.mapboxMatchedRouteService.RetrieveMatchedRoutesAsync(
                    inputMatchedRouteRequest,
                    cancellationToken);

            // then
            actualMatchedRoutes.Should().BeEquivalentTo(
                [expectedFirstRoute, expectedSecondRoute],
                options => options.WithStrictOrdering());

            this.mapboxBrokerMock.Verify(broker =>
                broker.GetMatchResponseAsync(
                    RouteProfile.Cycling,
                    "3.4,6.5;3.4,6.5;3.4,6.5",
                    "1700000000;1700000010;1700000020",
                    "7.5;5;12",
                    cancellationToken),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(null)]
        [InlineData(0.4)]
        public async Task ShouldRetrieveMatchedRoutesWithoutTimesIfTheyAreNotRisingAsync(double? secondsBetween)
        {
            // given
            DateTimeOffset time = DateTimeOffset.FromUnixTimeSeconds(1700000000);

            DateTimeOffset? nextTime =
                secondsBetween is null ? null : time.AddSeconds(secondsBetween.Value);

            var matchedRouteRequest = new MatchedRouteRequest
            {
                Points =
                [
                    CreateTracePoint(time, accuracyInMeters: null),
                    CreateTracePoint(nextTime, accuracyInMeters: null)
                ]
            };

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetMatchResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                    .ReturnsAsync(new MapboxMatchResponse { Code = "NoMatch" });

            // when
            List<MatchedRoute> actualMatchedRoutes =
                await this.mapboxMatchedRouteService.RetrieveMatchedRoutesAsync(
                    matchedRouteRequest,
                    TestContext.Current.CancellationToken);

            // then
            actualMatchedRoutes.Should().BeEmpty();

            this.mapboxBrokerMock.Verify(broker =>
                broker.GetMatchResponseAsync(
                    RouteProfile.Driving,
                    "3.4,6.5;3.4,6.5",
                    null,
                    null,
                    It.IsAny<CancellationToken>()),
                        Times.Once);
        }
    }
}
