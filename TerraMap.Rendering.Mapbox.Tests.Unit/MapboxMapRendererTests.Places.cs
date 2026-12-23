// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Rendering.Mapbox.Tests.Unit
{
    public partial class MapboxMapRendererTests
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
            await using MapboxMapRenderer mapboxMapRenderer = CreateRenderer();

            this.mapOrchestrationServiceMock.Setup(service =>
                service.RetrieveScreenPointByAnchorAsync(inputMapAnchor, cancellationToken))
                    .ReturnsAsync(expectedScreenPoint);

            this.mapOrchestrationServiceMock.Setup(service =>
                service.RetrieveCoordinateByPointAsync(inputScreenPoint, cancellationToken))
                    .ReturnsAsync(expectedCoordinate);

            // when
            ScreenPoint? actualScreenPoint =
                await mapboxMapRenderer.RetrieveScreenPointAsync(inputMapAnchor, cancellationToken);

            Coordinate actualCoordinate =
                await mapboxMapRenderer.RetrieveCoordinateAsync(inputScreenPoint, cancellationToken);

            // then
            actualScreenPoint.Should().Be(expectedScreenPoint);
            actualCoordinate.Should().BeSameAs(expectedCoordinate);
        }

        [Fact]
        public async Task ShouldRaisePlacesMovedAfterChangesAndWhileCameraMovesAsync()
        {
            // given
            int movedCount = 0;
            Action<MapCamera> cameraHandler = null;
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;

            this.mapOrchestrationServiceMock.Setup(service =>
                service.ListenToCameraChangesAsync(It.IsAny<Action<MapCamera>>(), It.IsAny<CancellationToken>()))
                    .Callback((Action<MapCamera> handler, CancellationToken _) => cameraHandler = handler);

            await using MapboxMapRenderer mapboxMapRenderer = CreateRenderer();
            mapboxMapRenderer.PlacesMoved += (_, _) => movedCount++;

            // when
            await mapboxMapRenderer.InitializeAsync(new MapState(), cancellationToken);
            await mapboxMapRenderer.AddOrUpdateSourceAsync(new MapSource(), cancellationToken);
            int changeMovedCount = movedCount;
            cameraHandler(CreateMapCamera(zoom: 3));
            cameraHandler(CreateMapCamera(zoom: 4));

            // then
            changeMovedCount.Should().Be(2);
            movedCount.Should().Be(4);
        }

        [Fact]
        public async Task ShouldNotRaisePlacesMovedWhenDisposedAsync()
        {
            // given
            int movedCount = 0;
            MapboxMapRenderer mapboxMapRenderer = CreateRenderer();
            mapboxMapRenderer.PlacesMoved += (_, _) => movedCount++;

            // when
            await mapboxMapRenderer.DisposeAsync();

            // then
            movedCount.Should().Be(0);
        }
    }
}
