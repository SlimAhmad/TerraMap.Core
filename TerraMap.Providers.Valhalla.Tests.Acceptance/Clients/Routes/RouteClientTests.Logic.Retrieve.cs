// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Valhalla.Models.Configurations;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace TerraMap.Providers.Valhalla.Tests.Acceptance.Clients.Routes
{
    public sealed partial class RouteClientTests
    {
        private const string RoutesJson = """
            {
              "code": "Ok",
              "routes": [
                {
                  "geometry": { "coordinates": [[7.4246, 43.7384], [7.4197, 43.7311]], "type": "LineString" },
                  "legs": [
                    {
                      "steps": [
                        {
                          "geometry": { "coordinates": [[7.4246, 43.7384], [7.4197, 43.7311]], "type": "LineString" },
                          "maneuver": {
                            "bearing_after": 200, "bearing_before": 0,
                            "location": [7.4246, 43.7384], "modifier": "left", "type": "depart",
                            "instruction": "Conduisez vers le sud."
                          },
                          "mode": "driving", "driving_side": "right", "name": "Boulevard Albert 1er",
                          "intersections": [], "weight": 300, "duration": 300, "distance": 1200.5
                        }
                      ],
                      "summary": "", "weight": 300, "duration": 300, "distance": 1200.5
                    }
                  ],
                  "weight_name": "routability", "weight": 300, "duration": 300, "distance": 1200.5
                },
                {
                  "geometry": { "coordinates": [[7.4246, 43.7384], [7.4197, 43.7311]], "type": "LineString" },
                  "legs": [{ "steps": [], "summary": "", "weight": 200, "duration": 240, "distance": 1500 }],
                  "weight_name": "routability", "weight": 200, "duration": 240, "distance": 1500
                }
              ],
              "waypoints": []
            }
            """;

        [Fact]
        public async Task ShouldRetrieveRoutesAsync()
        {
            // given
            SetupResponse(CreateJsonResponse(HttpStatusCode.OK, RoutesJson));

            // when
            List<Route> actualRoutes = await this.terraMapClient.RouteClient.RetrieveRoutesAsync(
                CreateRouteRequest(),
                TestContext.Current.CancellationToken);

            // then
            actualRoutes.Select(route => route.DistanceInMeters).Should().Equal(1200.5, 1500);
            actualRoutes[0].Path.Coordinates.Should().HaveCount(2);
            RouteStep actualStep = actualRoutes[0].Legs.Single().Steps.Single();
            actualStep.Instruction.Should().Be("Conduisez vers le sud.");
            actualStep.RoadName.Should().Be("Boulevard Albert 1er");
            actualStep.ManeuverType.Should().Be(RouteManeuverType.Depart);
            actualStep.ManeuverDirection.Should().Be(RouteManeuverDirection.Left);
            actualStep.ManeuverCoordinate.Latitude.Should().Be(43.7384);

            this.wireMockServer.LogEntries.Single().RequestMessage
                .Headers["User-Agent"].Should().Equal(UserAgent);
        }

        [Fact]
        public async Task ShouldRetrieveFastestRouteAsync()
        {
            // given
            SetupResponse(CreateJsonResponse(HttpStatusCode.OK, RoutesJson));

            // when
            Route actualRoute = await this.terraMapClient.RouteClient.RetrieveFastestRouteAsync(
                CreateRouteRequest(),
                TestContext.Current.CancellationToken);

            // then
            actualRoute.Duration.Should().Be(TimeSpan.FromMinutes(4));
        }

        [Fact]
        public async Task ShouldSendTruckLimitsAsync()
        {
            // given
            const string truckRequestJson = """
                {
                  "locations": [{ "lat": 43.7384, "lon": 7.4246 }, { "lat": 43.7311, "lon": 7.4197 }],
                  "costing": "truck",
                  "costing_options": {
                    "truck": { "height": 3.8, "weight": 30, "axle_load": 10, "hazmat": false }
                  },
                  "alternates": 2,
                  "language": "fr-FR",
                  "format": "osrm",
                  "shape_format": "geojson"
                }
                """;

            RouteRequest truckRouteRequest = CreateRouteRequest();
            truckRouteRequest.Profile = RouteProfile.Trucking;

            truckRouteRequest.Vehicle = new RouteVehicle
            {
                HeightInMeters = 3.8,
                WeightInTonnes = 30,
                AxleLoadInTonnes = 10
            };

            SetupResponse(CreateJsonResponse(HttpStatusCode.OK, RoutesJson), truckRequestJson);

            // when
            List<Route> actualRoutes = await this.terraMapClient.RouteClient.RetrieveRoutesAsync(
                truckRouteRequest,
                TestContext.Current.CancellationToken);

            // then
            actualRoutes.Should().HaveCount(2);
        }

        [Fact]
        public async Task ShouldSendNameOfLibraryIfAppGivesNoneAsync()
        {
            // given
            var valhallaConfiguration = new ValhallaConfiguration
            {
                ServerUrl = this.wireMockServer.Url,
                Timeout = TimeSpan.FromSeconds(5)
            };

            this.wireMockServer.Given(Request.Create()).RespondWith(Response.Create().WithBody(RoutesJson));
            using var valhallaRouteProvider = new ValhallaRouteProvider(valhallaConfiguration);

            // when
            await valhallaRouteProvider.GetRoutesAsync(
                CreateRouteRequest(),
                TestContext.Current.CancellationToken);

            // then
            this.wireMockServer.LogEntries.Single().RequestMessage.Headers["User-Agent"]
                .Should().Equal("TerraMap");
        }
    }
}
