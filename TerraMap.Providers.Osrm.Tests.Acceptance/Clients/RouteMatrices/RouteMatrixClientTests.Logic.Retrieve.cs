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

namespace TerraMap.Providers.Osrm.Tests.Acceptance.Clients.RouteMatrices
{
    public sealed partial class RouteMatrixClientTests
    {
        [Fact]
        public async Task ShouldRetrieveRouteMatrixAsync()
        {
            // given
            string json = """
                {
                  "code": "Ok",
                  "durations": [[95.5, null]], "distances": [[1200.5, null]],
                  "sources": [], "destinations": []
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
            actualRouteMatrix.Cells[0].Duration.Should().Be(TimeSpan.FromSeconds(95.5));
            actualRouteMatrix.Cells[0].DistanceInMeters.Should().Be(1200.5);
            actualRouteMatrix.Cells[1].DestinationIndex.Should().Be(1);
            actualRouteMatrix.Cells[1].Duration.Should().BeNull();
        }
    }
}
