// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Net;
using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Abstractions.OptimizedRoutes;

namespace TerraMap.Providers.Valhalla.Tests.Acceptance.Clients.OptimizedRoutes
{
    public sealed partial class OptimizedRouteClientTests
    {
        [Fact]
        public async Task ShouldRetrieveOptimizedRouteAsync()
        {
            // given
            string json = """
                {
                  "code": "Ok",
                  "waypoints": [
                    { "waypoint_index": 0 },
                    { "waypoint_index": 2 },
                    { "waypoint_index": 1 },
                    { "waypoint_index": 3 }
                  ],
                  "routes": [
                    {
                      "geometry": { "type": "LineString", "coordinates": [[7.4246, 43.7384], [7.41, 43.73]] },
                      "legs": [
                        { "distance": 700.5, "duration": 30.5, "steps": [] },
                        { "distance": 200, "duration": 15, "steps": [] },
                        { "distance": 300, "duration": 15, "steps": [] }
                      ],
                      "distance": 1200.5,
                      "duration": 60.5
                    }
                  ]
                }
                """;

            SetupResponse(HttpStatusCode.OK, json);

            // when
            OptimizedRoute actualOptimizedRoute =
                await this.terraMapClient.OptimizedRouteClient.RetrieveOptimizedRouteAsync(
                    CreateOptimizedRouteRequest(),
                    TestContext.Current.CancellationToken);

            // then
            actualOptimizedRoute.StopIndexes.Should().Equal(0, 2, 1);
            actualOptimizedRoute.Route.DistanceInMeters.Should().Be(1200.5);
            actualOptimizedRoute.Route.Duration.Should().Be(TimeSpan.FromSeconds(60.5));
            actualOptimizedRoute.Route.Legs.Should().HaveCount(3);
            actualOptimizedRoute.Route.Path.Coordinates.Should().HaveCount(2);
        }
    }
}
