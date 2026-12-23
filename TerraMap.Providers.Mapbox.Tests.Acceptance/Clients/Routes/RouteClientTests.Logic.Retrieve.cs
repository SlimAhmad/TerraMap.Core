// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Routes;

namespace TerraMap.Providers.Mapbox.Tests.Acceptance.Clients.Routes
{
    public sealed partial class RouteClientTests
    {
        [Fact]
        public async Task ShouldRetrieveRoutesAsync()
        {
            // given
            string json = """
                {
                  "code": "Ok", "uuid": "some-id", "waypoints": [],
                  "routes": [
                    {
                      "geometry": { "coordinates": [[7.4246, 43.7384], [7.4197, 43.7311]], "type": "LineString" },
                      "weight_name": "auto", "weight": 300, "duration": 300, "distance": 1200.5,
                      "legs": [
                        {
                          "summary": "", "weight": 300, "duration": 300, "distance": 1200.5,
                          "steps": [
                            {
                              "geometry": { "coordinates": [[7.4246, 43.7384], [7.4197, 43.7311]], "type": "LineString" },
                              "maneuver": {
                                "bearing_after": 200, "bearing_before": 0, "location": [7.4246, 43.7384],
                                "modifier": "left", "type": "depart", "instruction": "Conduisez vers le sud."
                              },
                              "mode": "driving", "driving_side": "right", "name": "Boulevard Albert 1er",
                              "intersections": [], "weight": 300, "duration": 300, "distance": 1200.5
                            }
                          ]
                        }
                      ]
                    }
                  ]
                }
                """;

            SetupResponse(HttpStatusCode.OK, json);

            // when
            List<Route> actualResult = await this.terraMapClient.RouteClient.RetrieveRoutesAsync(
                CreateRouteRequest(),
                TestContext.Current.CancellationToken);

            // then
            Route actualRoute = actualResult.Single();
            actualRoute.DistanceInMeters.Should().Be(1200.5);
            actualRoute.Path.Coordinates.Should().HaveCount(2);
            RouteStep actualStep = actualRoute.Legs.Single().Steps.Single();
            actualStep.RoadName.Should().Be("Boulevard Albert 1er");
            actualStep.Instruction.Should().Be("Conduisez vers le sud.");
            actualStep.ManeuverType.Should().Be(RouteManeuverType.Depart);
        }
    }
}
