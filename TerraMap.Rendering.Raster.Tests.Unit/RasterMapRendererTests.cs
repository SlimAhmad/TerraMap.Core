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
using TerraMap.Rendering.Raster.Models.Renderers;
using TerraMap.Rendering.Raster.Models.Renderers.Exceptions;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;
using TerraMap.Rendering.Raster.Models.Services.Orchestrations.Maps.Exceptions;
using TerraMap.Rendering.Raster.Services.Orchestrations.Maps;
using Xeptions;

namespace TerraMap.Rendering.Raster.Tests.Unit
{
    public partial class RasterMapRendererTests
    {
        private readonly Mock<IMapOrchestrationService> mapOrchestrationServiceMock;

        public RasterMapRendererTests() =>
            this.mapOrchestrationServiceMock = new Mock<IMapOrchestrationService>();

        [Fact]
        public async Task ShouldChangeMapAndRaiseInvalidatedAsync()
        {
            // given
            var mapState = new MapState();
            var mapViewport = new MapViewport();
            var mapSource = new MapSource();
            var mapLayer = new MapLayer();
            var mapImage = new MapImage();
            string id = Guid.NewGuid().ToString();
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            int invalidatedCount = 0;
            await using RasterMapRenderer rasterMapRenderer = CreateRenderer();
            rasterMapRenderer.Invalidated += (_, _) => invalidatedCount++;

            // when
            await rasterMapRenderer.InitializeAsync(mapState, cancellationToken);
            await rasterMapRenderer.ResizeAsync(mapViewport, cancellationToken);
            await rasterMapRenderer.AddOrUpdateSourceAsync(mapSource, cancellationToken);
            await rasterMapRenderer.AddOrUpdateLayerAsync(mapLayer, cancellationToken);
            await rasterMapRenderer.AddOrUpdateImageAsync(mapImage, cancellationToken);
            await rasterMapRenderer.RemoveLayerByIdAsync(id, cancellationToken);
            await rasterMapRenderer.RemoveSourceByIdAsync(id, cancellationToken);

            // then
            invalidatedCount.Should().Be(7);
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
        public async Task ShouldRaiseCameraChangedWithAppliedCameraAsync()
        {
            // given
            var inputMapCamera = new MapCamera();
            var setMapCamera = new MapCamera();
            var pannedMapCamera = new MapCamera();
            var zoomedMapCamera = new MapCamera();
            var turnedMapCamera = new MapCamera();
            var screenPoint = new ScreenPoint(X: 1, Y: 2);
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            var actualMapCameras = new List<MapCamera>();
            await using RasterMapRenderer rasterMapRenderer = CreateRenderer();
            rasterMapRenderer.CameraChanged += (_, arguments) => actualMapCameras.Add(arguments.Camera);

            this.mapOrchestrationServiceMock.Setup(service =>
                service.ModifyCameraAsync(inputMapCamera, null, cancellationToken))
                    .ReturnsAsync(setMapCamera);

            this.mapOrchestrationServiceMock.Setup(service =>
                service.ModifyCameraByPanAsync(3, 4, cancellationToken))
                    .ReturnsAsync(pannedMapCamera);

            this.mapOrchestrationServiceMock.Setup(service =>
                service.ModifyCameraByZoomAsync(screenPoint, 0.5, cancellationToken))
                    .ReturnsAsync(zoomedMapCamera);

            this.mapOrchestrationServiceMock.Setup(service =>
                service.ModifyCameraByRotationAsync(screenPoint, 15, cancellationToken))
                    .ReturnsAsync(turnedMapCamera);

            // when
            await rasterMapRenderer.SetCameraAsync(inputMapCamera, cancellationToken: cancellationToken);
            await rasterMapRenderer.PanAsync(deltaX: 3, deltaY: 4, cancellationToken);
            await rasterMapRenderer.ZoomAsync(screenPoint, zoomDelta: 0.5, cancellationToken);
            await rasterMapRenderer.RotateAsync(screenPoint, bearingDelta: 15, cancellationToken);

            // then
            actualMapCameras.Should().HaveCount(4);
            actualMapCameras[0].Should().BeSameAs(setMapCamera);
            actualMapCameras[1].Should().BeSameAs(pannedMapCamera);
            actualMapCameras[2].Should().BeSameAs(zoomedMapCamera);
            actualMapCameras[3].Should().BeSameAs(turnedMapCamera);
        }

        [Fact]
        public async Task ShouldRaiseMapGesturedOnlyIfUserMovesMapAsync()
        {
            // given
            int gestureCount = 0;
            var gestureCounts = new List<int>();
            var screenPoint = new ScreenPoint(X: 1, Y: 2);
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            await using RasterMapRenderer rasterMapRenderer = CreateRenderer();
            rasterMapRenderer.MapGestured += (_, _) => gestureCount++;

            this.mapOrchestrationServiceMock.SetReturnsDefault(new ValueTask<MapCamera>(new MapCamera
            {
                Center = new Coordinate()
            }));

            // when
            await rasterMapRenderer.SetCameraAsync(new MapCamera(), cancellationToken: cancellationToken);
            gestureCounts.Add(gestureCount);
            await rasterMapRenderer.PanAsync(deltaX: 3, deltaY: 4, cancellationToken);
            gestureCounts.Add(gestureCount);
            await rasterMapRenderer.ZoomAsync(screenPoint, zoomDelta: 0.5, cancellationToken);
            gestureCounts.Add(gestureCount);
            await rasterMapRenderer.RotateAsync(screenPoint, bearingDelta: 15, cancellationToken);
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
            await using RasterMapRenderer rasterMapRenderer = CreateRenderer();
            rasterMapRenderer.MapTapped += (_, arguments) => actualArguments.Add(arguments);

            this.mapOrchestrationServiceMock.Setup(service =>
                service.RetrieveCoordinateByPointAsync(screenPoint, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(coordinate);

            // when
            await rasterMapRenderer.TapAsync(screenPoint, cancellationToken);

            // then
            actualArguments.Should().ContainSingle().Which.Should().BeEquivalentTo(expectedArguments);
        }

        [Fact]
        public async Task ShouldRaiseTileFailedWhenTileCannotBeLoadedAsync()
        {
            // given
            var expectedMapTileFailure = new MapTileFailure();
            var tileFailed = new TaskCompletionSource<MapTileFailure>();
            await using RasterMapRenderer rasterMapRenderer = CreateRenderer();
            rasterMapRenderer.TileFailed += (_, arguments) => tileFailed.TrySetResult(arguments.TileFailure);

            this.mapOrchestrationServiceMock.Setup(service =>
                service.LoadNextTileAsync(It.IsAny<Action<MapTileFailure>>(), It.IsAny<CancellationToken>()))
                    .Callback((Action<MapTileFailure> handler, CancellationToken _) => handler(expectedMapTileFailure))
                    .ReturnsAsync(false);

            // when
            await rasterMapRenderer.InitializeAsync(new MapState(), TestContext.Current.CancellationToken);

            // then
            MapTileFailure actualMapTileFailure = await tileFailed.Task.WaitAsync(
                TimeSpan.FromSeconds(10),
                TestContext.Current.CancellationToken);

            actualMapTileFailure.Should().BeSameAs(expectedMapTileFailure);
        }

        [Fact]
        public async Task ShouldRaiseFeatureTappedOnlyIfFeatureIsHitAsync()
        {
            // given
            var hitPoint = new ScreenPoint(X: 1, Y: 2);
            var emptyPoint = new ScreenPoint(X: 3, Y: 4);
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            var actualArguments = new List<MapFeatureTappedEventArgs>();
            await using RasterMapRenderer rasterMapRenderer = CreateRenderer();
            rasterMapRenderer.FeatureTapped += (_, arguments) => actualArguments.Add(arguments);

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
            await rasterMapRenderer.TapAsync(hitPoint, cancellationToken);
            await rasterMapRenderer.TapAsync(emptyPoint, cancellationToken);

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
            await using RasterMapRenderer rasterMapRenderer = CreateRenderer();

            this.mapOrchestrationServiceMock.Setup(service =>
                service.RetrieveCoordinateByPointAsync(screenPoint, cancellationToken))
                    .ReturnsAsync(expectedCoordinate);

            this.mapOrchestrationServiceMock.Setup(service =>
                service.RetrieveAttributionsAsync(cancellationToken))
                    .ReturnsAsync(expectedAttributions);

            // when
            await rasterMapRenderer.DrawAsync(canvas, cancellationToken);

            Coordinate actualCoordinate =
                await rasterMapRenderer.RetrieveCoordinateAsync(screenPoint, cancellationToken);

            List<string> actualAttributions = await rasterMapRenderer.RetrieveAttributionsAsync(cancellationToken);

            // then
            actualCoordinate.Should().BeSameAs(expectedCoordinate);
            actualAttributions.Should().BeSameAs(expectedAttributions);
            this.mapOrchestrationServiceMock.Verify(service => service.DrawMapAsync(canvas, cancellationToken));
        }

        [Fact]
        public async Task ShouldLoadTilesUntilNoneIsMissingAfterEveryChangeAsync()
        {
            // given
            int missingTileCount = 10;
            int invalidatedCount = 0;
            var allTilesLoaded = new TaskCompletionSource();

            this.mapOrchestrationServiceMock.Setup(service =>
                service.LoadNextTileAsync(It.IsAny<Action<MapTileFailure>>(), It.IsAny<CancellationToken>()))
                    .Returns(async () => Interlocked.Decrement(ref missingTileCount) >= 0);

            await using RasterMapRenderer rasterMapRenderer = CreateRenderer();

            rasterMapRenderer.Invalidated += (_, _) =>
            {
                if (Interlocked.Increment(ref invalidatedCount) == 11)
                {
                    allTilesLoaded.SetResult();
                }
            };

            // when
            await rasterMapRenderer.InitializeAsync(new MapState(), TestContext.Current.CancellationToken);

            // then
            await allTilesLoaded.Task.WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);
        }

        [Theory]
        [InlineData(null, 2)]
        [InlineData(403, 1)]
        public async Task ShouldRetryTilesOnlyIfServerCannotBeReachedAsync(int? statusCode, int expectedFailureCount)
        {
            // given
            int failureCount = 0;
            var mapTileFailure = new MapTileFailure();
            mapTileFailure.StatusCode = statusCode;

            await using var rasterMapRenderer = new RasterMapRenderer(
                this.mapOrchestrationServiceMock.Object,
                maximumTileRequestCount: 1,
                tileRetryDelay: TimeSpan.FromMilliseconds(50));

            this.mapOrchestrationServiceMock.Setup(service =>
                service.LoadNextTileAsync(It.IsAny<Action<MapTileFailure>>(), It.IsAny<CancellationToken>()))
                    .Returns(async (Action<MapTileFailure> handler, CancellationToken _) =>
                    {
                        if (failureCount < expectedFailureCount)
                        {
                            failureCount++;
                            handler(mapTileFailure);
                        }

                        return false;
                    });

            // when
            await rasterMapRenderer.InitializeAsync(new MapState(), TestContext.Current.CancellationToken);
            await Task.Delay(millisecondsDelay: 1500, TestContext.Current.CancellationToken);

            // then
            this.mapOrchestrationServiceMock.Verify(service =>
                service.LoadNextTileAsync(It.IsAny<Action<MapTileFailure>>(), It.IsAny<CancellationToken>()),
                    Times.Exactly(statusCode is null ? 3 : 1));
        }

        [Fact]
        public async Task ShouldStopLoadingTilesWhenDisposedAsync()
        {
            // given
            var tileRequested = new TaskCompletionSource<CancellationToken>();

            this.mapOrchestrationServiceMock.Setup(service =>
                service.LoadNextTileAsync(It.IsAny<Action<MapTileFailure>>(), It.IsAny<CancellationToken>()))
                    .Returns(async (Action<MapTileFailure> _, CancellationToken cancellationToken) =>
                    {
                        tileRequested.TrySetResult(cancellationToken);
                        await Task.Delay(Timeout.Infinite, cancellationToken);

                        return true;
                    });

            RasterMapRenderer rasterMapRenderer = CreateRenderer();
            await rasterMapRenderer.InitializeAsync(new MapState(), TestContext.Current.CancellationToken);

            CancellationToken loadToken = await tileRequested.Task.WaitAsync(
                TimeSpan.FromSeconds(10),
                TestContext.Current.CancellationToken);

            // when
            await rasterMapRenderer.DisposeAsync();
            await rasterMapRenderer.DisposeAsync();

            // then
            loadToken.IsCancellationRequested.Should().BeTrue();
        }

        [Fact]
        public async Task ShouldThrowRendererExceptionThatMatchesServiceExceptionAsync()
        {
            // given
            var innerException = new Xeption(Guid.NewGuid().ToString());
            await using RasterMapRenderer rasterMapRenderer = CreateRenderer();

            this.mapOrchestrationServiceMock.SetupSequence(service =>
                service.AddMapAsync(It.IsAny<MapState>(), It.IsAny<CancellationToken>()))
                    .Throws(new MapOrchestrationDependencyValidationException(message: "", innerException))
                    .Throws(new MapOrchestrationDependencyException(message: "", innerException))
                    .Throws(new MapOrchestrationServiceException(message: "", innerException))
                    .Throws(new OperationCanceledException());

            // when
            async Task InitializeAsync() =>
                await rasterMapRenderer.InitializeAsync(new MapState(), TestContext.Current.CancellationToken);

            var validationException = await Assert.ThrowsAsync<RasterMapRendererValidationException>(InitializeAsync);
            var dependencyException = await Assert.ThrowsAsync<RasterMapRendererDependencyException>(InitializeAsync);
            var serviceException = await Assert.ThrowsAsync<RasterMapRendererServiceException>(InitializeAsync);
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
            RasterMapRendererConfiguration noConfiguration = null;

            // when
            Action createAction = () => new RasterMapRenderer(noConfiguration);

            // then
            createAction.Should().Throw<ArgumentNullException>();
        }

        private RasterMapRenderer CreateRenderer()
        {
            return new RasterMapRenderer(
                this.mapOrchestrationServiceMock.Object,
                maximumTileRequestCount: 4,
                tileRetryDelay: TimeSpan.FromSeconds(30));
        }
    }
}
