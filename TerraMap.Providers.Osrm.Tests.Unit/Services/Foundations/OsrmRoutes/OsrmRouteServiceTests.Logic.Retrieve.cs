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
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Osrm.Models.Brokers.Osrms;

namespace TerraMap.Providers.Osrm.Tests.Unit.Services.Foundations.OsrmRoutes
{
    public partial class OsrmRouteServiceTests
    {
        [Theory]
        [InlineData("continue", "straight", RouteManeuverType.Continue, RouteManeuverDirection.Straight)]
        [InlineData("new name", "slight left", RouteManeuverType.Continue, RouteManeuverDirection.SlightLeft)]
        [InlineData("notification", null, RouteManeuverType.Continue, RouteManeuverDirection.None)]
        [InlineData("something new", null, RouteManeuverType.Continue, RouteManeuverDirection.None)]
        [InlineData("depart", null, RouteManeuverType.Depart, RouteManeuverDirection.None)]
        [InlineData("arrive", "right", RouteManeuverType.Arrive, RouteManeuverDirection.Right)]
        [InlineData("turn", "sharp right", RouteManeuverType.Turn, RouteManeuverDirection.SharpRight)]
        [InlineData("end of road", "left", RouteManeuverType.Turn, RouteManeuverDirection.Left)]
        [InlineData("roundabout turn", "sharp left", RouteManeuverType.Turn, RouteManeuverDirection.SharpLeft)]
        [InlineData("merge", "slight right", RouteManeuverType.Merge, RouteManeuverDirection.SlightRight)]
        [InlineData("fork", "left", RouteManeuverType.Fork, RouteManeuverDirection.Left)]
        [InlineData("on ramp", "right", RouteManeuverType.EnterRamp, RouteManeuverDirection.Right)]
        [InlineData("off ramp", "right", RouteManeuverType.ExitRamp, RouteManeuverDirection.Right)]
        [InlineData("roundabout", "right", RouteManeuverType.Roundabout, RouteManeuverDirection.Right)]
        [InlineData("rotary", "uturn", RouteManeuverType.Roundabout, RouteManeuverDirection.UTurn)]
        [InlineData("exit roundabout", "right", RouteManeuverType.ExitRoundabout, RouteManeuverDirection.Right)]
        [InlineData("exit rotary", "right", RouteManeuverType.ExitRoundabout, RouteManeuverDirection.Right)]
        public async Task ShouldRetrieveRoutesAsync(
            string osrmType,
            string osrmModifier,
            RouteManeuverType expectedType,
            RouteManeuverDirection expectedDirection)
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            RouteRequest inputRouteRequest = CreateRouteRequest();
            inputRouteRequest.IsAlternativesIncluded = true;
            string roadName = GetRandomString();

            var osrmManeuver = new OsrmManeuver
            {
                Location = [3.4, 6.5],
                Type = osrmType,
                Modifier = osrmModifier,
                Exit = 2
            };

            var osrmStep = new OsrmStep
            {
                Distance = 60.5,
                Duration = 7.5,
                Name = roadName,
                Geometry = new OsrmGeometry { Coordinates = [[3.4, 6.5], [3.41, 6.51]] },
                Maneuver = osrmManeuver
            };

            var unnamedOsrmStep = new OsrmStep
            {
                Name = "",
                Geometry = new OsrmGeometry { Coordinates = [[3.41, 6.51], [3.41, 6.51]] },
                Maneuver = new OsrmManeuver { Location = [3.41, 6.51], Type = "arrive" }
            };

            var osrmRoute = new OsrmRoute
            {
                Distance = 1234.5,
                Duration = 90,
                Geometry = new OsrmGeometry { Coordinates = [[3.4, 6.5], [3.41, 6.51]] },
                Legs = [new OsrmLeg { Distance = 60.5, Duration = 7.5, Steps = [osrmStep, unnamedOsrmStep] }]
            };

            var osrmRouteResponse = new OsrmRouteResponse { Code = "Ok", Routes = [osrmRoute] };
            var start = new Coordinate { Latitude = 6.5, Longitude = 3.4 };
            var end = new Coordinate { Latitude = 6.51, Longitude = 3.41 };

            var expectedStep = new RouteStep
            {
                Path = new LineString { Coordinates = [start, end] },
                DistanceInMeters = 60.5,
                Duration = TimeSpan.FromSeconds(7.5),
                RoadName = roadName,
                ManeuverCoordinate = start,
                ManeuverType = expectedType,
                ManeuverDirection = expectedDirection,
                RoundaboutExit = 2
            };

            var expectedUnnamedStep = new RouteStep
            {
                Path = new LineString { Coordinates = [end, end] },
                ManeuverCoordinate = end,
                ManeuverType = RouteManeuverType.Arrive
            };

            var expectedLeg = new RouteLeg
            {
                DistanceInMeters = 60.5,
                Duration = TimeSpan.FromSeconds(7.5),
                Steps = [expectedStep, expectedUnnamedStep]
            };

            var expectedRoute = new Route
            {
                Path = new LineString { Coordinates = [start, end] },
                DistanceInMeters = 1234.5,
                Duration = TimeSpan.FromSeconds(90),
                Legs = [expectedLeg]
            };

            this.osrmBrokerMock.Setup(broker =>
                broker.GetRouteResponseAsync(
                    inputRouteRequest.Profile,
                    "3.4,6.5;-0.0000001,-6.25",
                    true,
                    cancellationToken))
                        .ReturnsAsync(osrmRouteResponse);

            // when
            List<Route> actualRoutes =
                await this.osrmRouteService.RetrieveRoutesAsync(inputRouteRequest, cancellationToken);

            // then
            actualRoutes.Should().BeEquivalentTo([expectedRoute]);

            this.osrmBrokerMock.Verify(broker =>
                broker.GetRouteResponseAsync(
                    inputRouteRequest.Profile,
                    "3.4,6.5;-0.0000001,-6.25",
                    true,
                    cancellationToken),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData("NoRoute")]
        [InlineData("NoSegment")]
        public async Task ShouldRetrieveNoRoutesIfServerFindsNoneAsync(string code)
        {
            // given
            RouteRequest someRouteRequest = CreateRouteRequest();
            var osrmRouteResponse = new OsrmRouteResponse { Code = code, Message = GetRandomString() };

            this.osrmBrokerMock.Setup(broker =>
                broker.GetRouteResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<CancellationToken>()))
                        .ReturnsAsync(osrmRouteResponse);

            // when
            List<Route> actualRoutes =
                await this.osrmRouteService.RetrieveRoutesAsync(
                    someRouteRequest,
                    TestContext.Current.CancellationToken);

            // then
            actualRoutes.Should().BeEmpty();
        }
    }
}
