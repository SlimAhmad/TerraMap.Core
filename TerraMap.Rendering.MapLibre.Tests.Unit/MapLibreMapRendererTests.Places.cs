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
using TerraMap.Abstractions.Maps;

namespace TerraMap.Rendering.MapLibre.Tests.Unit
{
    public partial class MapLibreMapRendererTests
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
            await using MapLibreMapRenderer mapLibreMapRenderer = CreateRenderer();

            this.mapOrchestrationServiceMock.Setup(service =>
                service.RetrieveScreenPointByAnchorAsync(inputMapAnchor, cancellationToken))
                    .ReturnsAsync(expectedScreenPoint);

            this.mapOrchestrationServiceMock.Setup(service =>
                service.RetrieveCoordinateByPointAsync(inputScreenPoint, cancellationToken))
                    .ReturnsAsync(expectedCoordinate);

            // when
            ScreenPoint? actualScreenPoint =
                await mapLibreMapRenderer.RetrieveScreenPointAsync(inputMapAnchor, cancellationToken);

            Coordinate actualCoordinate =
                await mapLibreMapRenderer.RetrieveCoordinateAsync(inputScreenPoint, cancellationToken);

            // then
            actualScreenPoint.Should().Be(expectedScreenPoint);
            actualCoordinate.Should().BeSameAs(expectedCoordinate);
        }

        [Fact]
        public async Task ShouldRaisePlacesMovedForEveryFrameAsync()
        {
            // given
            Action redrawHandler = null;
            using var movedSemaphore = new SemaphoreSlim(initialCount: 0);

            this.mapOrchestrationServiceMock.Setup(service =>
                service.ListenToRedrawsAsync(It.IsAny<Action>(), It.IsAny<CancellationToken>()))
                    .Callback((Action handler, CancellationToken _) => redrawHandler = handler);

            await using MapLibreMapRenderer mapLibreMapRenderer = CreateRenderer();
            mapLibreMapRenderer.PlacesMoved += (_, _) => movedSemaphore.Release();

            // when
            await mapLibreMapRenderer.InitializeAsync(new MapState(), TestContext.Current.CancellationToken);
            await WaitAsync(movedSemaphore);
            redrawHandler();

            // then
            await WaitAsync(movedSemaphore);
        }
    }
}
