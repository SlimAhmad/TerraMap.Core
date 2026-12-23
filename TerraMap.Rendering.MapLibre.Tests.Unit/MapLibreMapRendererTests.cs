// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using SkiaSharp;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Rendering.MapLibre.Models.Renderers;
using TerraMap.Rendering.MapLibre.Models.Renderers.Exceptions;
using TerraMap.Rendering.MapLibre.Models.Services.Orchestrations.Maps.Exceptions;
using TerraMap.Rendering.MapLibre.Services.Orchestrations.Maps;
using TerraMap.Rendering.MapLibre.Styles.Models;
using Xeptions;

namespace TerraMap.Rendering.MapLibre.Tests.Unit
{
    public partial class MapLibreMapRendererTests
    {
        private readonly Mock<IMapOrchestrationService> mapOrchestrationServiceMock;

        public MapLibreMapRendererTests()
        {
            this.mapOrchestrationServiceMock = new Mock<IMapOrchestrationService>();

            this.mapOrchestrationServiceMock.Setup(service =>
                service.RetrieveCameraAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(CreateMapCamera(zoom: 1));
        }

        [Fact]
        public async Task ShouldChangeMapAsync()
        {
            // given
            var mapState = new MapState();
            var mapViewport = new MapViewport();
            var mapSource = new MapSource();
            var mapLayer = new MapLayer();
            var mapImage = new MapImage();
            string id = Guid.NewGuid().ToString();
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            await using MapLibreMapRenderer mapLibreMapRenderer = CreateRenderer();

            // when
            await mapLibreMapRenderer.InitializeAsync(mapState, cancellationToken);
            await mapLibreMapRenderer.ResizeAsync(mapViewport, cancellationToken);
            await mapLibreMapRenderer.AddOrUpdateSourceAsync(mapSource, cancellationToken);
            await mapLibreMapRenderer.AddOrUpdateLayerAsync(mapLayer, cancellationToken);
            await mapLibreMapRenderer.AddOrUpdateImageAsync(mapImage, cancellationToken);
            await mapLibreMapRenderer.RemoveLayerByIdAsync(id, cancellationToken);
            await mapLibreMapRenderer.RemoveSourceByIdAsync(id, cancellationToken);

            // then
            this.mapOrchestrationServiceMock.Verify(service => service.AddMapAsync(mapState, cancellationToken));

            this.mapOrchestrationServiceMock.Verify(service =>
                service.ModifyViewportAsync(mapViewport, cancellationToken));

            this.mapOrchestrationServiceMock.Verify(service =>
                service.AddOrModifySourceAsync(mapSource, cancellationToken));

            this.mapOrchestrationServiceMock.Verify(service =>
                service.AddOrModifyLayerAsync(mapLayer, cancellationToken));

            this.mapOrchestrationServiceMock.Verify(service =>
                service.AddOrModifyImageAsync(mapImage, cancellationToken));

            this.mapOrchestrationServiceMock.Verify(service => service.RemoveLayerByIdAsync(id, cancellationToken));
            this.mapOrchestrationServiceMock.Verify(service => service.RemoveSourceByIdAsync(id, cancellationToken));
        }

        [Fact]
        public async Task ShouldRaiseCameraChangedOnlyIfAppliedCameraDiffersAsync()
        {
            // given
            var inputMapCamera = new MapCamera();
            MapCamera setMapCamera = CreateMapCamera(zoom: 2);
            MapCamera pannedMapCamera = CreateMapCamera(zoom: 3);
            MapCamera sameMapCamera = CreateMapCamera(zoom: 3);
            MapCamera turnedMapCamera = CreateMapCamera(zoom: 4);
            var screenPoint = new ScreenPoint(X: 1, Y: 2);
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            var actualMapCameras = new List<MapCamera>();
            await using MapLibreMapRenderer mapLibreMapRenderer = CreateRenderer();
            mapLibreMapRenderer.CameraChanged += (_, arguments) => actualMapCameras.Add(arguments.Camera);

            this.mapOrchestrationServiceMock.Setup(service =>
                service.ModifyCameraAsync(inputMapCamera, null, cancellationToken))
                    .ReturnsAsync(setMapCamera);

            this.mapOrchestrationServiceMock.Setup(service =>
                service.ModifyCameraByPanAsync(3, 4, cancellationToken))
                    .ReturnsAsync(pannedMapCamera);

            this.mapOrchestrationServiceMock.Setup(service =>
                service.ModifyCameraByZoomAsync(screenPoint, 0.5, cancellationToken))
                    .ReturnsAsync(sameMapCamera);

            this.mapOrchestrationServiceMock.Setup(service =>
                service.ModifyCameraByRotationAsync(screenPoint, 15, cancellationToken))
                    .ReturnsAsync(turnedMapCamera);

            // when
            await mapLibreMapRenderer.SetCameraAsync(inputMapCamera, cancellationToken: cancellationToken);
            await mapLibreMapRenderer.PanAsync(deltaX: 3, deltaY: 4, cancellationToken);
            await mapLibreMapRenderer.ZoomAsync(screenPoint, zoomDelta: 0.5, cancellationToken);
            await mapLibreMapRenderer.RotateAsync(screenPoint, bearingDelta: 15, cancellationToken);

            // then
            actualMapCameras.Should().HaveCount(3);
            actualMapCameras[0].Should().BeSameAs(setMapCamera);
            actualMapCameras[1].Should().BeSameAs(pannedMapCamera);
            actualMapCameras[2].Should().BeSameAs(turnedMapCamera);
        }

        [Fact]
        public async Task ShouldRaiseMapGesturedOnlyIfUserMovesMapAsync()
        {
            // given
            int gestureCount = 0;
            var gestureCounts = new List<int>();
            var screenPoint = new ScreenPoint(X: 1, Y: 2);
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            await using MapLibreMapRenderer mapLibreMapRenderer = CreateRenderer();
            mapLibreMapRenderer.MapGestured += (_, _) => gestureCount++;

            this.mapOrchestrationServiceMock.SetReturnsDefault(new ValueTask<MapCamera>(new MapCamera
            {
                Center = new Coordinate()
            }));

            // when
            await mapLibreMapRenderer.SetCameraAsync(new MapCamera(), cancellationToken: cancellationToken);
            gestureCounts.Add(gestureCount);
            await mapLibreMapRenderer.PanAsync(deltaX: 3, deltaY: 4, cancellationToken);
            gestureCounts.Add(gestureCount);
            await mapLibreMapRenderer.ZoomAsync(screenPoint, zoomDelta: 0.5, cancellationToken);
            gestureCounts.Add(gestureCount);
            await mapLibreMapRenderer.RotateAsync(screenPoint, bearingDelta: 15, cancellationToken);
            gestureCounts.Add(gestureCount);

            // then
            gestureCounts.Should().Equal(0, 1, 2, 3);
        }

        [Fact]
        public async Task ShouldRaiseMapTappedOnEveryTapAsync()
        {
            // given
            var screenPoint = new ScreenPoint(X: 1, Y: 2);
            var coordinate = new Coordinate { Latitude = 6.5, Longitude = 3.4 };
            var expectedArguments = new MapTappedEventArgs(screenPoint, coordinate);
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            var actualArguments = new List<MapTappedEventArgs>();
            await using MapLibreMapRenderer mapLibreMapRenderer = CreateRenderer();
            mapLibreMapRenderer.MapTapped += (_, arguments) => actualArguments.Add(arguments);

            this.mapOrchestrationServiceMock.Setup(service =>
                service.RetrieveCoordinateByPointAsync(screenPoint, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(coordinate);

            // when
            await mapLibreMapRenderer.TapAsync(screenPoint, cancellationToken);

            // then
            actualArguments.Should().ContainSingle().Which.Should().BeEquivalentTo(expectedArguments);
        }

        [Fact]
        public async Task ShouldRaiseTileFailedWhenTileCannotBeLoadedAsync()
        {
            // given
            Action<MapTileFailure> tileFailureHandler = null;
            var expectedMapTileFailure = new MapTileFailure();
            var actualMapTileFailures = new List<MapTileFailure>();
            await using MapLibreMapRenderer mapLibreMapRenderer = CreateRenderer();
            mapLibreMapRenderer.TileFailed += (_, arguments) => actualMapTileFailures.Add(arguments.TileFailure);

            this.mapOrchestrationServiceMock.Setup(service =>
                service.ListenToTileFailuresAsync(
                    It.IsAny<Action<MapTileFailure>>(),
                    It.IsAny<CancellationToken>()))
                        .Callback((Action<MapTileFailure> handler, CancellationToken _) =>
                            tileFailureHandler = handler);

            // when
            await mapLibreMapRenderer.InitializeAsync(new MapState(), TestContext.Current.CancellationToken);
            tileFailureHandler?.Invoke(expectedMapTileFailure);

            // then
            actualMapTileFailures.Should().ContainSingle().Which.Should().BeSameAs(expectedMapTileFailure);
        }

        [Fact]
        public async Task ShouldRaiseFeatureTappedOnlyIfFeatureIsHitAsync()
        {
            // given
            var hitPoint = new ScreenPoint(X: 1, Y: 2);
            var emptyPoint = new ScreenPoint(X: 3, Y: 4);
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            var actualArguments = new List<MapFeatureTappedEventArgs>();
            await using MapLibreMapRenderer mapLibreMapRenderer = CreateRenderer();
            mapLibreMapRenderer.FeatureTapped += (_, arguments) => actualArguments.Add(arguments);

            var sceneFeature = new SceneFeature
            {
                LayerId = Guid.NewGuid().ToString(),
                FeatureId = Guid.NewGuid().ToString(),
                Coordinate = new Coordinate()
            };

            this.mapOrchestrationServiceMock.Setup(service =>
                service.RetrieveFeatureByPointAsync(hitPoint, cancellationToken))
                    .ReturnsAsync(sceneFeature);

            // when
            await mapLibreMapRenderer.TapAsync(hitPoint, cancellationToken);
            await mapLibreMapRenderer.TapAsync(emptyPoint, cancellationToken);

            // then
            actualArguments.Should().ContainSingle().Which.Should().BeEquivalentTo(sceneFeature);
        }

        [Fact]
        public async Task ShouldDrawAndRetrieveAsync()
        {
            // given
            using var canvas = new SKCanvas(new SKBitmap(width: 1, height: 1));
            var screenPoint = new ScreenPoint(X: 1, Y: 2);
            var expectedCoordinate = new Coordinate();
            List<string> expectedAttributions = [Guid.NewGuid().ToString()];
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            await using MapLibreMapRenderer mapLibreMapRenderer = CreateRenderer();

            this.mapOrchestrationServiceMock.Setup(service =>
                service.RetrieveCoordinateByPointAsync(screenPoint, cancellationToken))
                    .ReturnsAsync(expectedCoordinate);

            this.mapOrchestrationServiceMock.Setup(service =>
                service.RetrieveAttributionsAsync(cancellationToken))
                    .ReturnsAsync(expectedAttributions);

            // when
            await mapLibreMapRenderer.DrawAsync(canvas, cancellationToken);

            Coordinate actualCoordinate =
                await mapLibreMapRenderer.RetrieveCoordinateAsync(screenPoint, cancellationToken);

            List<string> actualAttributions = await mapLibreMapRenderer.RetrieveAttributionsAsync(cancellationToken);

            // then
            actualCoordinate.Should().BeSameAs(expectedCoordinate);
            actualAttributions.Should().BeSameAs(expectedAttributions);
            this.mapOrchestrationServiceMock.Verify(service => service.DrawMapAsync(canvas, cancellationToken));
        }

        [Fact]
        public async Task ShouldLoadFrameWhenMapNeedsToBeDrawnAsync()
        {
            // given
            Action redrawHandler = null;
            using var invalidatedSemaphore = new SemaphoreSlim(initialCount: 0);

            this.mapOrchestrationServiceMock.Setup(service =>
                service.ListenToRedrawsAsync(It.IsAny<Action>(), It.IsAny<CancellationToken>()))
                    .Callback((Action handler, CancellationToken _) => redrawHandler = handler);

            await using MapLibreMapRenderer mapLibreMapRenderer = CreateRenderer();
            mapLibreMapRenderer.Invalidated += (_, _) => invalidatedSemaphore.Release();

            // when
            await mapLibreMapRenderer.InitializeAsync(new MapState(), TestContext.Current.CancellationToken);
            await WaitAsync(invalidatedSemaphore);
            redrawHandler();
            await WaitAsync(invalidatedSemaphore);

            // then
            this.mapOrchestrationServiceMock.Verify(service =>
                service.LoadFrameAsync(It.IsAny<CancellationToken>()),
                    Times.Exactly(2));
        }

        [Fact]
        public async Task ShouldLoadNextFrameIfFrameFailedAsync()
        {
            // given
            Action redrawHandler = null;
            using var loadedSemaphore = new SemaphoreSlim(initialCount: 0);
            using var invalidatedSemaphore = new SemaphoreSlim(initialCount: 0);
            int frameCount = 0;

            this.mapOrchestrationServiceMock.Setup(service =>
                service.ListenToRedrawsAsync(It.IsAny<Action>(), It.IsAny<CancellationToken>()))
                    .Callback((Action handler, CancellationToken _) => redrawHandler = handler);

            this.mapOrchestrationServiceMock.Setup(service =>
                service.LoadFrameAsync(It.IsAny<CancellationToken>()))
                    .Returns(async () =>
                    {
                        loadedSemaphore.Release();

                        if (Interlocked.Increment(ref frameCount) == 1)
                        {
                            throw new Exception();
                        }
                    });

            await using MapLibreMapRenderer mapLibreMapRenderer = CreateRenderer();
            mapLibreMapRenderer.Invalidated += (_, _) => invalidatedSemaphore.Release();

            // when
            await mapLibreMapRenderer.InitializeAsync(new MapState(), TestContext.Current.CancellationToken);
            await WaitAsync(loadedSemaphore);
            redrawHandler();

            // then
            await WaitAsync(invalidatedSemaphore);
        }

        [Fact]
        public async Task ShouldRaiseCameraChangedWhileMapMovesAsync()
        {
            // given
            MapCamera movedMapCamera = CreateMapCamera(zoom: 9);
            using var changedSemaphore = new SemaphoreSlim(initialCount: 0);
            var actualMapCameras = new List<MapCamera>();

            this.mapOrchestrationServiceMock.SetupSequence(service =>
                service.RetrieveCameraAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(CreateMapCamera(zoom: 1))
                    .ReturnsAsync(movedMapCamera);

            await using MapLibreMapRenderer mapLibreMapRenderer = CreateRenderer();

            mapLibreMapRenderer.CameraChanged += (_, arguments) =>
            {
                actualMapCameras.Add(arguments.Camera);
                changedSemaphore.Release();
            };

            // when
            await mapLibreMapRenderer.InitializeAsync(new MapState(), TestContext.Current.CancellationToken);
            await WaitAsync(changedSemaphore);
            await WaitAsync(changedSemaphore);

            // then
            actualMapCameras.Should().HaveCount(2);
            actualMapCameras[1].Should().BeSameAs(movedMapCamera);
        }

        [Fact]
        public async Task ShouldStopLoadingFramesAndRemoveMapWhenDisposedAsync()
        {
            // given
            var frameRequested = new TaskCompletionSource<CancellationToken>();

            this.mapOrchestrationServiceMock.Setup(service =>
                service.LoadFrameAsync(It.IsAny<CancellationToken>()))
                    .Returns(async (CancellationToken cancellationToken) =>
                    {
                        frameRequested.TrySetResult(cancellationToken);
                        await Task.Delay(Timeout.Infinite, cancellationToken);
                    });

            MapLibreMapRenderer mapLibreMapRenderer = CreateRenderer();
            await mapLibreMapRenderer.InitializeAsync(new MapState(), TestContext.Current.CancellationToken);

            CancellationToken loadToken = await frameRequested.Task.WaitAsync(
                TimeSpan.FromSeconds(10),
                TestContext.Current.CancellationToken);

            // when
            await mapLibreMapRenderer.DisposeAsync();
            await mapLibreMapRenderer.DisposeAsync();

            // then
            loadToken.IsCancellationRequested.Should().BeTrue();

            this.mapOrchestrationServiceMock.Verify(service =>
                service.RemoveMapAsync(It.IsAny<CancellationToken>()),
                    Times.Once);
        }

        [Fact]
        public async Task ShouldThrowRendererExceptionThatMatchesServiceExceptionAsync()
        {
            // given
            var innerException = new Xeption(Guid.NewGuid().ToString());
            await using MapLibreMapRenderer mapLibreMapRenderer = CreateRenderer();

            this.mapOrchestrationServiceMock.SetupSequence(service =>
                service.AddMapAsync(It.IsAny<MapState>(), It.IsAny<CancellationToken>()))
                    .Throws(new MapOrchestrationDependencyValidationException(message: "", innerException))
                    .Throws(new MapOrchestrationDependencyException(message: "", innerException))
                    .Throws(new MapOrchestrationServiceException(message: "", innerException))
                    .Throws(new OperationCanceledException());

            // when
            async Task InitializeAsync() =>
                await mapLibreMapRenderer.InitializeAsync(new MapState(), TestContext.Current.CancellationToken);

            var validationException = await Assert.ThrowsAsync<MapLibreMapRendererValidationException>(InitializeAsync);
            var dependencyException = await Assert.ThrowsAsync<MapLibreMapRendererDependencyException>(InitializeAsync);
            var serviceException = await Assert.ThrowsAsync<MapLibreMapRendererServiceException>(InitializeAsync);
            await Assert.ThrowsAsync<OperationCanceledException>(InitializeAsync);

            // then
            validationException.InnerException.Should().BeSameAs(innerException);
            dependencyException.InnerException.Should().BeSameAs(innerException);
            serviceException.InnerException.Should().BeSameAs(innerException);
        }

        [Fact]
        public void ShouldThrowArgumentNullExceptionIfConfigurationIsNull()
        {
            // given
            MapLibreMapRendererConfiguration noConfiguration = null;

            // when
            Action createAction = () => new MapLibreMapRenderer(noConfiguration);

            // then
            createAction.Should().Throw<ArgumentNullException>();
        }

        private MapLibreMapRenderer CreateRenderer() =>
            new MapLibreMapRenderer(this.mapOrchestrationServiceMock.Object);

        private static MapCamera CreateMapCamera(double zoom)
        {
            return new MapCamera
            {
                Center = new Coordinate(),
                Zoom = zoom
            };
        }

        private static async Task WaitAsync(SemaphoreSlim semaphore)
        {
            bool isReleased = await semaphore.WaitAsync(
                TimeSpan.FromSeconds(10),
                TestContext.Current.CancellationToken);

            isReleased.Should().BeTrue();
        }
    }
}
