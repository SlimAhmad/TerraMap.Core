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
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Valhalla.Models.Brokers.Valhallas;

namespace TerraMap.Providers.Valhalla.Tests.Unit.Services.Foundations.ValhallaRoutes
{
    public partial class ValhallaRouteServiceTests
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
            string valhallaType,
            string valhallaModifier,
            RouteManeuverType expectedType,
            RouteManeuverDirection expectedDirection)
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            RouteRequest inputRouteRequest = CreateRouteRequest();
            inputRouteRequest.IsAlternativesIncluded = true;
            inputRouteRequest.Language = GetRandomString();
            string roadName = GetRandomString();

            var valhallaManeuver = new ValhallaManeuver
            {
                Location = [3.4, 6.5],
                Type = valhallaType,
                Modifier = valhallaModifier,
                Exit = 2,
                Instruction = roadName
            };

            var valhallaStep = new ValhallaStep
            {
                Distance = 60.5,
                Duration = 7.5,
                Name = roadName,
                Geometry = new ValhallaGeometry { Coordinates = [[3.4, 6.5], [3.41, 6.51]] },
                Maneuver = valhallaManeuver
            };

            var unnamedValhallaStep = new ValhallaStep
            {
                Name = "",
                Geometry = new ValhallaGeometry { Coordinates = [[3.41, 6.51], [3.41, 6.51]] },
                Maneuver = new ValhallaManeuver { Location = [3.41, 6.51], Type = "arrive" }
            };

            var valhallaLeg = new ValhallaLeg
            {
                Distance = 60.5,
                Duration = 7.5,
                Steps = [valhallaStep, unnamedValhallaStep]
            };

            var valhallaRoute = new ValhallaRoute
            {
                Distance = 1234.5,
                Duration = 90,
                Geometry = new ValhallaGeometry { Coordinates = [[3.4, 6.5], [3.41, 6.51]] },
                Legs = [valhallaLeg]
            };

            var valhallaRouteResponse = new ValhallaRouteResponse { Code = "Ok", Routes = [valhallaRoute] };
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

            var expectedValhallaRouteRequest = new ValhallaRouteRequest
            {
                Locations =
                [
                    new ValhallaLocation { Lat = 6.5, Lon = 3.4 },
                    new ValhallaLocation { Lat = -6.25, Lon = -0.0000001 }
                ],

                Costing = "bicycle",
                Alternates = 2,
                Language = inputRouteRequest.Language,
                Format = "osrm",
                ShapeFormat = "geojson"
            };

            this.valhallaBrokerMock.Setup(broker =>
                broker.PostRouteRequestAsync(
                    It.Is(SameValhallaRouteRequestAs(expectedValhallaRouteRequest)),
                    cancellationToken))
                        .ReturnsAsync(valhallaRouteResponse);

            // when
            List<Route> actualRoutes =
                await this.valhallaRouteService.RetrieveRoutesAsync(inputRouteRequest, cancellationToken);

            // then
            actualRoutes.Should().BeEquivalentTo([expectedRoute]);

            this.valhallaBrokerMock.Verify(broker =>
                broker.PostRouteRequestAsync(
                    It.Is(SameValhallaRouteRequestAs(expectedValhallaRouteRequest)),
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
            var valhallaRouteResponse = new ValhallaRouteResponse { Code = code, Message = GetRandomString() };

            this.valhallaBrokerMock.Setup(broker =>
                broker.PostRouteRequestAsync(
                    It.IsAny<ValhallaRouteRequest>(),
                    It.IsAny<CancellationToken>()))
                        .ReturnsAsync(valhallaRouteResponse);

            // when
            List<Route> actualRoutes =
                await this.valhallaRouteService.RetrieveRoutesAsync(
                    someRouteRequest,
                    TestContext.Current.CancellationToken);

            // then
            actualRoutes.Should().BeEmpty();
        }

        [Theory]
        [InlineData(RouteProfile.Driving, "auto", true, 3)]
        [InlineData(RouteProfile.Trucking, "truck", false, 2)]
        [InlineData(RouteProfile.Walking, "pedestrian", false, 2)]
        public async Task ShouldAskForWhatValhallaCanDoAsync(
            RouteProfile routeProfile,
            string expectedCosting,
            bool isAlternativesIncluded,
            int waypointCount)
        {
            // given
            var inputRouteRequest = new RouteRequest
            {
                Waypoints = Enumerable.Repeat(new Coordinate(), waypointCount).ToList(),
                Profile = routeProfile,
                IsAlternativesIncluded = isAlternativesIncluded
            };

            this.valhallaBrokerMock.Setup(broker =>
                broker.PostRouteRequestAsync(
                    It.IsAny<ValhallaRouteRequest>(),
                    It.IsAny<CancellationToken>()))
                        .ReturnsAsync(new ValhallaRouteResponse { Code = "NoRoute" });

            // when
            await this.valhallaRouteService.RetrieveRoutesAsync(
                inputRouteRequest,
                TestContext.Current.CancellationToken);

            // then
            this.valhallaBrokerMock.Verify(broker =>
                broker.PostRouteRequestAsync(
                    It.Is<ValhallaRouteRequest>(valhallaRouteRequest =>
                        valhallaRouteRequest.Costing == expectedCosting
                            && valhallaRouteRequest.Alternates == 0
                            && valhallaRouteRequest.Locations.Count == waypointCount),
                    It.IsAny<CancellationToken>()),
                        Times.Once);
        }

        [Fact]
        public async Task ShouldSendRouteVehicleOnRetrieveAsync()
        {
            // given
            var routeVehicle = new RouteVehicle
            {
                HeightInMeters = 3.8,
                WidthInMeters = 2.5,
                LengthInMeters = 16.5,
                WeightInTonnes = 30,
                AxleLoadInTonnes = 10,
                IsCarryingHazardousGoods = true
            };

            var expectedTruckOptions = new ValhallaVehicleOptions
            {
                Height = 3.8,
                Width = 2.5,
                Length = 16.5,
                Weight = 30,
                AxleLoad = 10,
                Hazmat = true
            };

            // when
            ValhallaCostingOptions truckOptions = await SendAsync(RouteProfile.Trucking, routeVehicle);
            ValhallaCostingOptions carOptions = await SendAsync(RouteProfile.Driving, routeVehicle);
            ValhallaCostingOptions noOptions = await SendAsync(RouteProfile.Trucking, routeVehicle: null);

            // then
            truckOptions.Should().BeEquivalentTo(new ValhallaCostingOptions { Truck = expectedTruckOptions });

            carOptions.Should().BeEquivalentTo(new ValhallaCostingOptions
            {
                Auto = new ValhallaVehicleOptions { Height = 3.8, Width = 2.5 }
            });

            noOptions.Should().BeNull();
        }

        private async Task<ValhallaCostingOptions> SendAsync(RouteProfile routeProfile, RouteVehicle routeVehicle)
        {
            RouteRequest routeRequest = CreateRouteRequest();
            routeRequest.Profile = routeProfile;
            routeRequest.Vehicle = routeVehicle;
            ValhallaRouteRequest actualValhallaRouteRequest = null;

            this.valhallaBrokerMock.Setup(broker =>
                broker.PostRouteRequestAsync(
                    It.IsAny<ValhallaRouteRequest>(),
                    It.IsAny<CancellationToken>()))
                        .Callback((ValhallaRouteRequest valhallaRouteRequest, CancellationToken _) =>
                            actualValhallaRouteRequest = valhallaRouteRequest)
                                .ReturnsAsync(new ValhallaRouteResponse { Code = "NoRoute" });

            await this.valhallaRouteService.RetrieveRoutesAsync(
                routeRequest,
                TestContext.Current.CancellationToken);

            return actualValhallaRouteRequest.CostingOptions;
        }
    }
}
