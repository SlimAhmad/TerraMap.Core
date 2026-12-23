// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Abstractions.MatchedRoutes;

namespace TerraMap.Providers.Osrm.Tests.Acceptance.Clients.MatchedRoutes
{
    public sealed partial class MatchedRouteClientTests
    {
        [Fact]
        public async Task ShouldRetrieveMatchedRoutesAsync()
        {
            // given
            string json = """
                {
                  "code": "Ok",
                  "matchings": [
                    {
                      "confidence": 0.9, "distance": 850.5, "duration": 90, "weight": 90,
                      "weight_name": "routability", "legs": [],
                      "geometry": { "coordinates": [[7.4245, 43.7383], [7.4198, 43.7312]], "type": "LineString" }
                    }
                  ],
                  "tracepoints": [
                    {
                      "matchings_index": 0, "waypoint_index": 0, "alternatives_count": 0,
                      "location": [7.4245, 43.7383], "name": "Boulevard Albert 1er", "hint": "", "distance": 5
                    },
                    null,
                    {
                      "matchings_index": 0, "waypoint_index": 1, "alternatives_count": 0,
                      "location": [7.4198, 43.7312], "name": "", "hint": "", "distance": 5
                    }
                  ]
                }
                """;

            SetupResponse(HttpStatusCode.OK, json);

            // when
            List<MatchedRoute> actualMatchedRoute =
                await this.terraMapClient.MatchedRouteClient.RetrieveMatchedRoutesAsync(
                    CreateMatchedRouteRequest(),
                    TestContext.Current.CancellationToken);

            // then
            MatchedRoute matchedRoute = actualMatchedRoute.Single();
            matchedRoute.DistanceInMeters.Should().Be(850.5);
            matchedRoute.Confidence.Should().Be(0.9);
            matchedRoute.Path.Coordinates.Should().HaveCount(2);
            matchedRoute.Points.Select(point => point.TraceIndex).Should().Equal(0, 2);
            matchedRoute.Points[0].RoadName.Should().Be("Boulevard Albert 1er");
            matchedRoute.Points[1].RoadName.Should().BeNull();
        }
    }
}
