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
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Abstractions.Renderers.Exceptions;
using TerraMap.Rendering.Mapbox.Models.Renderers.Exceptions;
using TerraMap.Rendering.Mapbox.Models.Services.Foundations.Scenes.Exceptions;
using TerraMap.Rendering.Mapbox.Models.Services.Orchestrations.Maps.Exceptions;
using TerraMap.Rendering.Mapbox.Services.Orchestrations.Maps;
using TerraMap.Rendering.MapLibre.Styles.Models;
using Xeptions;

namespace TerraMap.Rendering.Mapbox.Tests.Unit
{
    public partial class MapboxMapRendererTests
    {
        private readonly Mock<IMapOrchestrationService> mapOrchestrationServiceMock;

        public MapboxMapRendererTests()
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
            await using MapboxMapRenderer mapboxMapRenderer = CreateRenderer();

            // when
            await mapboxMapRenderer.InitializeAsync(mapState, cancellationToken);
            await mapboxMapRenderer.ResizeAsync(mapViewport, cancellationToken);
            await mapboxMapRenderer.AddOrUpdateSourceAsync(mapSource, cancellationToken);
            await mapboxMapRenderer.AddOrUpdateLayerAsync(mapLayer, cancellationToken);
            await mapboxMapRenderer.AddOrUpdateImageAsync(mapImage, cancellationToken);
            await mapboxMapRenderer.RemoveLayerByIdAsync(id, cancellationToken);
            await mapboxMapRenderer.RemoveSourceByIdAsync(id, cancellationToken);

            // then
            this.mapOrchestrationServiceMock.Verify(service => service.AddMapAsync(mapState, cancellationToken));

            this.mapOrchestrationServiceMock.Verify(service =>
                service.RetrieveCameraAsync(cancellationToken),
                    Times.Exactly(2));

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
        public async Task ShouldRaiseCameraChangedOnlyIfCameraDiffersAsync()
        {
            // given
            Action<MapCamera> cameraChangeHandler = null;
            var inputMapCamera = new MapCamera();
            MapCamera setMapCamera = CreateMapCamera(zoom: 2);
            MapCamera draggedMapCamera = CreateMapCamera(zoom: 3);
            MapCamera sameMapCamera = CreateMapCamera(zoom: 3);
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            var actualMapCameras = new List<MapCamera>();
            await using MapboxMapRenderer mapboxMapRenderer = CreateRenderer();
            mapboxMapRenderer.CameraChanged += (_, arguments) => actualMapCameras.Add(arguments.Camera);

            this.mapOrchestrationServiceMock.Setup(service =>
                service.ListenToCameraChangesAsync(It.IsAny<Action<MapCamera>>(), cancellationToken))
                    .Callback((Action<MapCamera> handler, CancellationToken _) => cameraChangeHandler = handler);

            this.mapOrchestrationServiceMock.Setup(service =>
                service.ModifyCameraAsync(inputMapCamera, null, cancellationToken))
                    .ReturnsAsync(setMapCamera);

            // when
            await mapboxMapRenderer.InitializeAsync(new MapState(), cancellationToken);
            await mapboxMapRenderer.SetCameraAsync(inputMapCamera, cancellationToken: cancellationToken);
            cameraChangeHandler(draggedMapCamera);
            cameraChangeHandler(sameMapCamera);

            // then
            actualMapCameras.Should().HaveCount(3);
            actualMapCameras[1].Should().BeSameAs(setMapCamera);
            actualMapCameras[2].Should().BeSameAs(draggedMapCamera);
        }

        [Fact]
        public async Task ShouldNotRaiseReturnedCameraIfMapReportedNewerCameraAsync()
        {
            // given
            Action<MapCamera> cameraChangeHandler = null;
            var inputMapCamera = new MapCamera();
            MapCamera returnedMapCamera = CreateMapCamera(zoom: 2);
            MapCamera reportedMapCamera = CreateMapCamera(zoom: 3);
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            var actualMapCameras = new List<MapCamera>();
            await using MapboxMapRenderer mapboxMapRenderer = CreateRenderer();

            this.mapOrchestrationServiceMock.Setup(service =>
                service.ListenToCameraChangesAsync(It.IsAny<Action<MapCamera>>(), cancellationToken))
                    .Callback((Action<MapCamera> handler, CancellationToken _) => cameraChangeHandler = handler);

            this.mapOrchestrationServiceMock.Setup(service =>
                service.ModifyCameraAsync(inputMapCamera, null, cancellationToken))
                    .Callback(() => cameraChangeHandler(reportedMapCamera))
                    .ReturnsAsync(returnedMapCamera);

            await mapboxMapRenderer.InitializeAsync(new MapState(), cancellationToken);
            mapboxMapRenderer.CameraChanged += (_, arguments) => actualMapCameras.Add(arguments.Camera);

            // when
            await mapboxMapRenderer.SetCameraAsync(inputMapCamera, cancellationToken: cancellationToken);

            // then
            actualMapCameras.Should().ContainSingle().Which.Should().BeSameAs(reportedMapCamera);
        }

        [Fact]
        public async Task ShouldRaiseMapTappedOnEveryTapAsync()
        {
            // given
            Func<ScreenPoint, ValueTask> tapHandler = null;
            var screenPoint = new ScreenPoint(X: 1, Y: 2);
            var coordinate = new Coordinate { Latitude = 6.5, Longitude = 3.4 };
            var expectedArguments = new MapTappedEventArgs(screenPoint, coordinate);
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            var actualArguments = new List<MapTappedEventArgs>();
            await using MapboxMapRenderer mapboxMapRenderer = CreateRenderer();
            mapboxMapRenderer.MapTapped += (_, arguments) => actualArguments.Add(arguments);

            this.mapOrchestrationServiceMock.Setup(service =>
                service.ListenToTapsAsync(
                    It.IsAny<Func<ScreenPoint, ValueTask>>(),
                    It.IsAny<CancellationToken>()))
                        .Callback((Func<ScreenPoint, ValueTask> handler, CancellationToken _) => tapHandler = handler);

            this.mapOrchestrationServiceMock.Setup(service =>
                service.RetrieveCoordinateByPointAsync(screenPoint, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(coordinate);

            // when
            await mapboxMapRenderer.InitializeAsync(new MapState(), cancellationToken);
            await tapHandler(screenPoint);

            // then
            actualArguments.Should().ContainSingle().Which.Should().BeEquivalentTo(expectedArguments);
        }

        [Fact]
        public async Task ShouldRaiseMapGesturedWhenUserMovesMapAsync()
        {
            // given
            Action gestureHandler = null;
            int gestureCount = 0;
            await using MapboxMapRenderer mapboxMapRenderer = CreateRenderer();
            mapboxMapRenderer.MapGestured += (_, _) => gestureCount++;

            this.mapOrchestrationServiceMock.Setup(service =>
                service.ListenToGesturesAsync(It.IsAny<Action>(), It.IsAny<CancellationToken>()))
                    .Callback((Action handler, CancellationToken _) => gestureHandler = handler);

            // when
            await mapboxMapRenderer.InitializeAsync(new MapState(), TestContext.Current.CancellationToken);
            gestureHandler?.Invoke();

            // then
            gestureCount.Should().Be(1);
        }

        [Fact]
        public async Task ShouldRaiseTileFailedWhenTileCannotBeLoadedAsync()
        {
            // given
            Action<MapTileFailure> tileFailureHandler = null;
            var expectedMapTileFailure = new MapTileFailure();
            var actualMapTileFailures = new List<MapTileFailure>();
            await using MapboxMapRenderer mapboxMapRenderer = CreateRenderer();
            mapboxMapRenderer.TileFailed += (_, arguments) => actualMapTileFailures.Add(arguments.TileFailure);

            this.mapOrchestrationServiceMock.Setup(service =>
                service.ListenToTileFailuresAsync(
                    It.IsAny<Action<MapTileFailure>>(),
                    It.IsAny<CancellationToken>()))
                        .Callback((Action<MapTileFailure> handler, CancellationToken _) =>
                            tileFailureHandler = handler);

            // when
            await mapboxMapRenderer.InitializeAsync(new MapState(), TestContext.Current.CancellationToken);
            tileFailureHandler?.Invoke(expectedMapTileFailure);

            // then
            actualMapTileFailures.Should().ContainSingle().Which.Should().BeSameAs(expectedMapTileFailure);
        }

        [Fact]
        public async Task ShouldRaiseFeatureTappedOnlyIfFeatureIsHitAsync()
        {
            // given
            Func<ScreenPoint, ValueTask> tapHandler = null;
            var hitPoint = new ScreenPoint(X: 1, Y: 2);
            var emptyPoint = new ScreenPoint(X: 3, Y: 4);
            var actualArguments = new List<MapFeatureTappedEventArgs>();
            await using MapboxMapRenderer mapboxMapRenderer = CreateRenderer();
            mapboxMapRenderer.FeatureTapped += (_, arguments) => actualArguments.Add(arguments);

            var sceneFeature = new SceneFeature
            {
                LayerId = Guid.NewGuid().ToString(),
                FeatureId = Guid.NewGuid().ToString(),
                Coordinate = new Coordinate()
            };

            this.mapOrchestrationServiceMock.Setup(service =>
                service.ListenToTapsAsync(
                    It.IsAny<Func<ScreenPoint, ValueTask>>(),
                    It.IsAny<CancellationToken>()))
                        .Callback((Func<ScreenPoint, ValueTask> handler, CancellationToken _) => tapHandler = handler);

            this.mapOrchestrationServiceMock.Setup(service =>
                service.RetrieveFeatureByPointAsync(hitPoint, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(sceneFeature);

            // when
            await mapboxMapRenderer.InitializeAsync(new MapState(), TestContext.Current.CancellationToken);
            await tapHandler(hitPoint);
            await tapHandler(emptyPoint);

            // then
            actualArguments.Should().ContainSingle().Which.Should().BeEquivalentTo(sceneFeature);
        }

        [Fact]
        public async Task ShouldRemoveMapOnlyOnceWhenDisposedAsync()
        {
            // given
            MapboxMapRenderer mapboxMapRenderer = CreateRenderer();

            // when
            await mapboxMapRenderer.DisposeAsync();
            await mapboxMapRenderer.DisposeAsync();

            // then
            this.mapOrchestrationServiceMock.Verify(service =>
                service.RemoveMapAsync(It.IsAny<CancellationToken>()),
                    Times.Once);
        }

        [Fact]
        public async Task ShouldThrowConnectionExceptionOnInitializeIfConnectionIsMissingAsync()
        {
            // given
            var innerException = new Exception();

            var disconnectedSceneException =
                new DisconnectedSceneException(message: "", innerException, innerException.Data);

            await using MapboxMapRenderer mapboxMapRenderer = CreateRenderer();

            this.mapOrchestrationServiceMock.Setup(service =>
                service.AddMapAsync(It.IsAny<MapState>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(new MapOrchestrationDependencyException(message: "", disconnectedSceneException));

            // when
            ValueTask initializeTask =
                mapboxMapRenderer.InitializeAsync(new MapState(), TestContext.Current.CancellationToken);

            // then
            MapboxMapRendererDependencyException actualException =
                await Assert.ThrowsAnyAsync<MapboxMapRendererDependencyException>(initializeTask.AsTask);

            actualException.Should().BeAssignableTo<IMapRendererConnectionException>();
            actualException.InnerException.Should().BeSameAs(disconnectedSceneException);
        }

        [Fact]
        public async Task ShouldThrowRendererExceptionThatMatchesServiceExceptionAsync()
        {
            // given
            var innerException = new Xeption(Guid.NewGuid().ToString());
            await using MapboxMapRenderer mapboxMapRenderer = CreateRenderer();

            this.mapOrchestrationServiceMock.SetupSequence(service =>
                service.AddMapAsync(It.IsAny<MapState>(), It.IsAny<CancellationToken>()))
                    .Throws(new MapOrchestrationDependencyValidationException(message: "", innerException))
                    .Throws(new MapOrchestrationDependencyException(message: "", innerException))
                    .Throws(new MapOrchestrationServiceException(message: "", innerException))
                    .Throws(new OperationCanceledException());

            // when
            async Task InitializeAsync() =>
                await mapboxMapRenderer.InitializeAsync(new MapState(), TestContext.Current.CancellationToken);

            var validationException =
                await Assert.ThrowsAsync<MapboxMapRendererValidationException>(InitializeAsync);

            var dependencyException =
                await Assert.ThrowsAsync<MapboxMapRendererDependencyException>(InitializeAsync);

            var serviceException =
                await Assert.ThrowsAsync<MapboxMapRendererServiceException>(InitializeAsync);

            await Assert.ThrowsAsync<OperationCanceledException>(InitializeAsync);

            // then
            validationException.InnerException.Should().BeSameAs(innerException);
            dependencyException.InnerException.Should().BeSameAs(innerException);
            serviceException.InnerException.Should().BeSameAs(innerException);
        }

        private MapboxMapRenderer CreateRenderer() =>
            new Mock<MapboxMapRenderer>(this.mapOrchestrationServiceMock.Object) { CallBase = true }.Object;

        private static MapCamera CreateMapCamera(double zoom)
        {
            return new MapCamera
            {
                Center = new Coordinate(),
                Zoom = zoom
            };
        }
    }
}
