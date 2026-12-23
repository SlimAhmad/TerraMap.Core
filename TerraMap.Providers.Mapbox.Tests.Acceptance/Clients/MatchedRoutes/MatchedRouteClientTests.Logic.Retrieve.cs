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
using TerraMap.Abstractions.MatchedRoutes;
using TerraMap.Abstractions.Routes;

namespace TerraMap.Providers.Mapbox.Tests.Acceptance.Clients.MatchedRoutes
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
                      "weight_name": "auto", "legs": [],
                      "geometry": { "coordinates": [[7.4245, 43.7383], [7.4198, 43.7312]], "type": "LineString" }
                    }
                  ],
                  "tracepoints": [
                    {
                      "matchings_index": 0, "waypoint_index": 0, "alternatives_count": 0,
                      "location": [7.4245, 43.7383], "name": "Boulevard Albert 1er", "distance": 5
                    },
                    null
                  ]
                }
                """;

            SetupResponse(HttpStatusCode.OK, json);

            // when
            List<MatchedRoute> actualResult = await this.terraMapClient.MatchedRouteClient.RetrieveMatchedRoutesAsync(
                CreateMatchedRouteRequest(),
                TestContext.Current.CancellationToken);

            // then
            MatchedRoute actualMatchedRoute = actualResult.Single();
            actualMatchedRoute.DistanceInMeters.Should().Be(850.5);
            actualMatchedRoute.Confidence.Should().Be(0.9);
            actualMatchedRoute.Points.Single().RoadName.Should().Be("Boulevard Albert 1er");
        }
    }
}
