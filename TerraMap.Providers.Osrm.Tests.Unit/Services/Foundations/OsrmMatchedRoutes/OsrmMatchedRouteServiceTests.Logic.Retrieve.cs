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
using TerraMap.Providers.Osrm.Models.Brokers.Osrms;

namespace TerraMap.Providers.Osrm.Tests.Unit.Services.Foundations.OsrmMatchedRoutes
{
    public partial class OsrmMatchedRouteServiceTests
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

            var firstOsrmMatching = new OsrmMatching
            {
                Confidence = 0.75,
                Distance = 1200.5,
                Duration = 60.5,
                Geometry = new OsrmGeometry { Coordinates = [[3.4, 6.5], [3.41, 6.51]] }
            };

            var secondOsrmMatching = new OsrmMatching
            {
                Geometry = new OsrmGeometry { Coordinates = [[3.41, 6.51]] }
            };

            var osrmMatchResponse = new OsrmMatchResponse
            {
                Code = "Ok",
                Matchings = [firstOsrmMatching, secondOsrmMatching],
                Tracepoints =
                [
                    new OsrmTracepoint { MatchingsIndex = 0, Location = [3.4, 6.5], Name = "Marina Road" },
                    null,
                    new OsrmTracepoint { MatchingsIndex = 1, Location = [3.41, 6.51], Name = "" }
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

            this.osrmBrokerMock.Setup(broker =>
                broker.GetMatchResponseAsync(
                    RouteProfile.Cycling,
                    "3.4,6.5;3.4,6.5;3.4,6.5",
                    "1700000000;1700000010;1700000020",
                    "7.5;5;12",
                    cancellationToken))
                        .ReturnsAsync(osrmMatchResponse);

            // when
            List<MatchedRoute> actualMatchedRoutes =
                await this.osrmMatchedRouteService.RetrieveMatchedRoutesAsync(
                    inputMatchedRouteRequest,
                    cancellationToken);

            // then
            actualMatchedRoutes.Should().BeEquivalentTo(
                [expectedFirstRoute, expectedSecondRoute],
                options => options.WithStrictOrdering());

            this.osrmBrokerMock.Verify(broker =>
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

            this.osrmBrokerMock.Setup(broker =>
                broker.GetMatchResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                    .ReturnsAsync(new OsrmMatchResponse { Code = "NoMatch" });

            // when
            List<MatchedRoute> actualMatchedRoutes =
                await this.osrmMatchedRouteService.RetrieveMatchedRoutesAsync(
                    matchedRouteRequest,
                    TestContext.Current.CancellationToken);

            // then
            actualMatchedRoutes.Should().BeEmpty();

            this.osrmBrokerMock.Verify(broker =>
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
