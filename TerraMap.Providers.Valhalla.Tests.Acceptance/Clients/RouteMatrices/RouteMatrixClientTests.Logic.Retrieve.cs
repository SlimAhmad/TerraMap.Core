// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Abstractions.RouteMatrices;

namespace TerraMap.Providers.Valhalla.Tests.Acceptance.Clients.RouteMatrices
{
    public sealed partial class RouteMatrixClientTests
    {
        [Fact]
        public async Task ShouldRetrieveRouteMatrixAsync()
        {
            // given
            string json = """
                {
                  "algorithm": "costmatrix",
                  "units": "kilometers",
                  "sources_to_targets": [
                    [
                      { "distance": 1.25, "time": 95, "to_index": 0, "from_index": 0 },
                      { "distance": null, "time": null, "to_index": 1, "from_index": 0 }
                    ]
                  ]
                }
                """;

            SetupResponse(HttpStatusCode.OK, json);

            // when
            RouteMatrix actualRouteMatrix =
                await this.terraMapClient.RouteMatrixClient.RetrieveRouteMatrixAsync(
                    CreateRouteMatrixRequest(),
                    TestContext.Current.CancellationToken);

            // then
            actualRouteMatrix.Cells.Should().HaveCount(2);
            actualRouteMatrix.Cells[0].Duration.Should().Be(TimeSpan.FromSeconds(95));
            actualRouteMatrix.Cells[0].DistanceInMeters.Should().Be(1250);
            actualRouteMatrix.Cells[1].DestinationIndex.Should().Be(1);
            actualRouteMatrix.Cells[1].Duration.Should().BeNull();
        }
    }
}
