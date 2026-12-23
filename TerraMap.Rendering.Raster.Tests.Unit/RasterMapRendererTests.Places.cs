// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Rendering.Raster.Tests.Unit
{
    public partial class RasterMapRendererTests
    {
        [Fact]
        public async Task ShouldRetrievePlacesAsync()
        {
            // given
            var inputMapAnchor = new MapAnchor();
            var inputScreenPoint = new ScreenPoint(X: 3, Y: 4);
            var expectedScreenPoint = new ScreenPoint(X: 1, Y: 2);
            var expectedCoordinate = new Coordinate();
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            await using RasterMapRenderer rasterMapRenderer = CreateRenderer();

            this.mapOrchestrationServiceMock.Setup(service =>
                service.RetrieveScreenPointByAnchorAsync(inputMapAnchor, cancellationToken))
                    .ReturnsAsync(expectedScreenPoint);

            this.mapOrchestrationServiceMock.Setup(service =>
                service.RetrieveCoordinateByPointAsync(inputScreenPoint, cancellationToken))
                    .ReturnsAsync(expectedCoordinate);

            // when
            ScreenPoint? actualScreenPoint =
                await rasterMapRenderer.RetrieveScreenPointAsync(inputMapAnchor, cancellationToken);

            Coordinate actualCoordinate =
                await rasterMapRenderer.RetrieveCoordinateAsync(inputScreenPoint, cancellationToken);

            // then
            actualScreenPoint.Should().Be(expectedScreenPoint);
            actualCoordinate.Should().BeSameAs(expectedCoordinate);
        }

        [Fact]
        public async Task ShouldRaisePlacesMovedAfterEveryChangeAsync()
        {
            // given
            int movedCount = 0;
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            await using RasterMapRenderer rasterMapRenderer = CreateRenderer();
            rasterMapRenderer.PlacesMoved += (_, _) => movedCount++;

            // when
            await rasterMapRenderer.InitializeAsync(new MapState(), cancellationToken);
            await rasterMapRenderer.ResizeAsync(new MapViewport(), cancellationToken);
            await rasterMapRenderer.PanAsync(deltaX: 1, deltaY: 1, cancellationToken);
            await rasterMapRenderer.AddOrUpdateSourceAsync(new MapSource(), cancellationToken);

            // then
            movedCount.Should().Be(4);
        }
    }
}
