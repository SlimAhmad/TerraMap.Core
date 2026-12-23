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
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.MapboxRoutes
{
    public partial class MapboxRouteServiceTests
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
            string mapboxType,
            string mapboxModifier,
            RouteManeuverType expectedType,
            RouteManeuverDirection expectedDirection)
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            RouteRequest inputRouteRequest = CreateRouteRequest();
            inputRouteRequest.IsAlternativesIncluded = true;
            inputRouteRequest.Language = GetRandomString();
            string roadName = GetRandomString();

            var mapboxManeuver = new MapboxManeuver
            {
                Location = [3.4, 6.5],
                Type = mapboxType,
                Modifier = mapboxModifier,
                Exit = 2,
                Instruction = roadName
            };

            var mapboxStep = new MapboxStep
            {
                Distance = 60.5,
                Duration = 7.5,
                Name = roadName,
                Geometry = new MapboxGeometry { Coordinates = [[3.4, 6.5], [3.41, 6.51]] },
                Maneuver = mapboxManeuver
            };

            var unnamedMapboxStep = new MapboxStep
            {
                Name = "",
                Geometry = new MapboxGeometry { Coordinates = [[3.41, 6.51], [3.41, 6.51]] },
                Maneuver = new MapboxManeuver { Location = [3.41, 6.51], Type = "arrive" }
            };

            var mapboxRoute = new MapboxRoute
            {
                Distance = 1234.5,
                Duration = 90,
                Geometry = new MapboxGeometry { Coordinates = [[3.4, 6.5], [3.41, 6.51]] },
                Legs = [new MapboxLeg { Distance = 60.5, Duration = 7.5, Steps = [mapboxStep, unnamedMapboxStep] }]
            };

            var mapboxRouteResponse = new MapboxRouteResponse { Code = "Ok", Routes = [mapboxRoute] };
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
                RoundaboutExit = 2,
                Instruction = roadName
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

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetRouteResponseAsync(
                    inputRouteRequest.Profile,
                    "3.4,6.5;-0.0000001,-6.25",
                    true,
                    inputRouteRequest.Language,
                    It.IsAny<RouteVehicle>(),
                    cancellationToken))
                        .ReturnsAsync(mapboxRouteResponse);

            // when
            List<Route> actualRoutes =
                await this.mapboxRouteService.RetrieveRoutesAsync(inputRouteRequest, cancellationToken);

            // then
            actualRoutes.Should().BeEquivalentTo([expectedRoute]);

            this.mapboxBrokerMock.Verify(broker =>
                broker.GetRouteResponseAsync(
                    inputRouteRequest.Profile,
                    "3.4,6.5;-0.0000001,-6.25",
                    true,
                    inputRouteRequest.Language,
                    It.IsAny<RouteVehicle>(),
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
            var mapboxRouteResponse = new MapboxRouteResponse { Code = code, Message = GetRandomString() };

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetRouteResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<string>(),
                    It.IsAny<RouteVehicle>(),
                    It.IsAny<CancellationToken>()))
                        .ReturnsAsync(mapboxRouteResponse);

            // when
            List<Route> actualRoutes =
                await this.mapboxRouteService.RetrieveRoutesAsync(
                    someRouteRequest,
                    TestContext.Current.CancellationToken);

            // then
            actualRoutes.Should().BeEmpty();
        }

        [Fact]
        public async Task ShouldNotAskForAlternativesOnFootAsync()
        {
            // given
            RouteRequest walkingRouteRequest = CreateRouteRequest();
            walkingRouteRequest.Profile = RouteProfile.Walking;
            walkingRouteRequest.IsAlternativesIncluded = true;

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetRouteResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<string>(),
                    It.IsAny<RouteVehicle>(),
                    It.IsAny<CancellationToken>()))
                        .ReturnsAsync(new MapboxRouteResponse { Code = "NoRoute" });

            // when
            await this.mapboxRouteService.RetrieveRoutesAsync(
                walkingRouteRequest,
                TestContext.Current.CancellationToken);

            // then
            this.mapboxBrokerMock.Verify(broker =>
                broker.GetRouteResponseAsync(
                    RouteProfile.Walking,
                    It.IsAny<string>(),
                    false,
                    null,
                    It.IsAny<RouteVehicle>(),
                    It.IsAny<CancellationToken>()),
                        Times.Once);
        }

        [Fact]
        public async Task ShouldSendRouteVehicleOnRetrieveAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            RouteRequest inputRouteRequest = CreateRouteRequest();
            inputRouteRequest.Vehicle = new RouteVehicle { HeightInMeters = 3.8 };

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetRouteResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<string>(),
                    It.IsAny<RouteVehicle>(),
                    It.IsAny<CancellationToken>()))
                        .ReturnsAsync(new MapboxRouteResponse { Code = "NoRoute" });

            // when
            await this.mapboxRouteService.RetrieveRoutesAsync(inputRouteRequest, cancellationToken);

            // then
            this.mapboxBrokerMock.Verify(broker =>
                broker.GetRouteResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<string>(),
                    inputRouteRequest.Vehicle,
                    cancellationToken),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
