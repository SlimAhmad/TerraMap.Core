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
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.MapboxRouteMatrices
{
    public partial class MapboxRouteMatrixServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveRouteMatrixAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            RouteMatrixRequest inputRouteMatrixRequest = CreateRouteMatrixRequest();

            var mapboxTableResponse = new MapboxTableResponse
            {
                Code = "Ok",
                Durations = [[60.5], [null]],
                Distances = [[1200.5], [null]]
            };

            var expectedCell = new RouteMatrixCell
            {
                OriginIndex = 0,
                DestinationIndex = 0,
                Duration = TimeSpan.FromSeconds(60.5),
                DistanceInMeters = 1200.5
            };

            var expectedUnreachableCell = new RouteMatrixCell { OriginIndex = 1, DestinationIndex = 0 };

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetTableResponseAsync(
                    RouteProfile.Cycling,
                    "3.4,6.5;-0.0000001,-6.25;3.5,6.6",
                    "0;1",
                    "2",
                    cancellationToken))
                        .ReturnsAsync(mapboxTableResponse);

            // when
            RouteMatrix actualRouteMatrix =
                await this.mapboxRouteMatrixService.RetrieveRouteMatrixAsync(
                    inputRouteMatrixRequest,
                    cancellationToken);

            // then
            actualRouteMatrix.Cells.Should().BeEquivalentTo(
                [expectedCell, expectedUnreachableCell],
                options => options.WithStrictOrdering());

            this.mapboxBrokerMock.Verify(broker =>
                broker.GetTableResponseAsync(
                    RouteProfile.Cycling,
                    "3.4,6.5;-0.0000001,-6.25;3.5,6.6",
                    "0;1",
                    "2",
                    cancellationToken),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveUnreachableCellsIfServerFindsNoTableAsync()
        {
            // given
            RouteMatrixRequest someRouteMatrixRequest = CreateRouteMatrixRequest();
            var mapboxTableResponse = new MapboxTableResponse { Code = "NoRoute", Message = GetRandomString() };

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetTableResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                    .ReturnsAsync(mapboxTableResponse);

            // when
            RouteMatrix actualRouteMatrix =
                await this.mapboxRouteMatrixService.RetrieveRouteMatrixAsync(
                    someRouteMatrixRequest,
                    TestContext.Current.CancellationToken);

            // then
            actualRouteMatrix.Cells.Should().HaveCount(2);
            actualRouteMatrix.Cells.Should().OnlyContain(cell => cell.Duration == null);
        }
    }
}
