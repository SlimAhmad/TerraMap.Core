// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Net;
using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Abstractions.Routes;

namespace TerraMap.Providers.Mapbox.Tests.Acceptance.Clients.RouteMatrices
{
    public sealed partial class RouteMatrixClientTests
    {
        [Fact]
        public async Task ShouldRetrieveRouteMatrixAsync()
        {
            // given
            string json = """
                {
                  "code": null,
                  "durations": [[95.5, null]], "distances": [[1200.5, null]],
                  "sources": [], "destinations": []
                }
                """;

            SetupResponse(HttpStatusCode.OK, json);

            // when
            RouteMatrix actualResult = await this.terraMapClient.RouteMatrixClient.RetrieveRouteMatrixAsync(
                CreateRouteMatrixRequest(),
                TestContext.Current.CancellationToken);

            // then
            actualResult.Cells.Should().HaveCount(2);
            actualResult.Cells[0].Duration.Should().Be(TimeSpan.FromSeconds(95.5));
            actualResult.Cells[0].DistanceInMeters.Should().Be(1200.5);
            actualResult.Cells[1].DestinationIndex.Should().Be(1);
            actualResult.Cells[1].Duration.Should().BeNull();
        }
    }
}
