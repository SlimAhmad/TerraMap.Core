// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Moq;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Blazor.Models.Renderers;
using TerraMap.Blazor.Models.Renderers.Exceptions;
using TerraMap.Blazor.Models.Services.Orchestrations.Maps.Exceptions;
using TerraMap.Blazor.Services.Orchestrations.Maps;
using TerraMap.Rendering.MapLibre.Styles.Models;
using Xeptions;

namespace TerraMap.Blazor.Tests.Unit
{
    public partial class MapLibreWebMapRendererTests
    {
        private readonly Mock<IMapOrchestrationService> mapOrchestrationServiceMock;

        public MapLibreWebMapRendererTests()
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
            var mapElement = new ElementReference(Guid.NewGuid().ToString());
            var mapState = new MapState();
            var mapViewport = new MapViewport();
            var mapSource = new MapSource();
            var mapLayer = new MapLayer();
            var mapImage = new MapImage();
            string id = Guid.NewGuid().ToString();
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            await using MapLibreWebMapRenderer mapLibreWebMapRenderer = CreateRenderer();

            // when
            await mapLibreWebMapRenderer.AttachAsync(mapElement, cancellationToken);
            await mapLibreWebMapRenderer.InitializeAsync(mapState, cancellationToken);
            await mapLibreWebMapRenderer.ResizeAsync(mapViewport, cancellationToken);
            await mapLibreWebMapRenderer.AddOrUpdateSourceAsync(mapSource, cancellationToken);
            await mapLibreWebMapRenderer.AddOrUpdateLayerAsync(mapLayer, cancellationToken);
            await mapLibreWebMapRenderer.AddOrUpdateImageAsync(mapImage, cancellationToken);
            await mapLibreWebMapRenderer.RemoveLayerByIdAsync(id, cancellationToken);
            await mapLibreWebMapRenderer.RemoveSourceByIdAsync(id, cancellationToken);

            // then
            this.mapOrchestrationServiceMock.Verify(service =>
                service.ModifyElementAsync(mapElement, cancellationToken));

            this.mapOrchestrationServiceMock.Verify(service => service.AddMapAsync(mapState, cancellationToken));

            this.mapOrchestrationServiceMock.Verify(service => service.RefreshSizeAsync(cancellationToken));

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
            await using MapLibreWebMapRenderer mapLibreWebMapRenderer = CreateRenderer();
            mapLibreWebMapRenderer.CameraChanged += (_, arguments) => actualMapCameras.Add(arguments.Camera);

            this.mapOrchestrationServiceMock.Setup(service =>
                service.ListenToCameraChangesAsync(It.IsAny<Action<MapCamera>>(), cancellationToken))
                    .Callback((Action<MapCamera> handler, CancellationToken _) => cameraChangeHandler = handler);

            this.mapOrchestrationServiceMock.Setup(service =>
                service.ModifyCameraAsync(inputMapCamera, null, cancellationToken))
                    .ReturnsAsync(setMapCamera);

            // when
            await mapLibreWebMapRenderer.InitializeAsync(new MapState(), cancellationToken);
            await mapLibreWebMapRenderer.SetCameraAsync(inputMapCamera, cancellationToken: cancellationToken);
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
            await using MapLibreWebMapRenderer mapLibreWebMapRenderer = CreateRenderer();

            this.mapOrchestrationServiceMock.Setup(service =>
                service.ListenToCameraChangesAsync(It.IsAny<Action<MapCamera>>(), cancellationToken))
                    .Callback((Action<MapCamera> handler, CancellationToken _) => cameraChangeHandler = handler);

            this.mapOrchestrationServiceMock.Setup(service =>
                service.ModifyCameraAsync(inputMapCamera, null, cancellationToken))
                    .Callback(() => cameraChangeHandler(reportedMapCamera))
                    .ReturnsAsync(returnedMapCamera);

            await mapLibreWebMapRenderer.InitializeAsync(new MapState(), cancellationToken);
            mapLibreWebMapRenderer.CameraChanged += (_, arguments) => actualMapCameras.Add(arguments.Camera);

            // when
            await mapLibreWebMapRenderer.SetCameraAsync(inputMapCamera, cancellationToken: cancellationToken);

            // then
            actualMapCameras.Should().ContainSingle().Which.Should().BeSameAs(reportedMapCamera);
        }

        [Fact]
        public async Task ShouldRaiseFeatureTappedOnlyIfFeatureIsHitAsync()
        {
            // given
            Func<ScreenPoint, ValueTask> tapHandler = null;
            var hitPoint = new ScreenPoint(X: 1, Y: 2);
            var emptyPoint = new ScreenPoint(X: 3, Y: 4);
            var actualArguments = new List<MapFeatureTappedEventArgs>();
            await using MapLibreWebMapRenderer mapLibreWebMapRenderer = CreateRenderer();
            mapLibreWebMapRenderer.FeatureTapped += (_, arguments) => actualArguments.Add(arguments);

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
            await mapLibreWebMapRenderer.InitializeAsync(new MapState(), TestContext.Current.CancellationToken);
            await tapHandler(hitPoint);
            await tapHandler(emptyPoint);

            // then
            actualArguments.Should().ContainSingle().Which.Should().BeEquivalentTo(sceneFeature);
        }

        [Fact]
        public async Task ShouldRemoveMapOnlyOnceWhenDisposedAsync()
        {
            // given
            MapLibreWebMapRenderer mapLibreWebMapRenderer = CreateRenderer();

            // when
            await mapLibreWebMapRenderer.DisposeAsync();
            await mapLibreWebMapRenderer.DisposeAsync();

            // then
            this.mapOrchestrationServiceMock.Verify(service =>
                service.RemoveMapAsync(It.IsAny<CancellationToken>()),
                    Times.Once);
        }

        [Fact]
        public async Task ShouldThrowRendererExceptionThatMatchesServiceExceptionAsync()
        {
            // given
            var innerException = new Xeption(Guid.NewGuid().ToString());
            await using MapLibreWebMapRenderer mapLibreWebMapRenderer = CreateRenderer();

            this.mapOrchestrationServiceMock.SetupSequence(service =>
                service.AddMapAsync(It.IsAny<MapState>(), It.IsAny<CancellationToken>()))
                    .Throws(new MapOrchestrationDependencyValidationException(message: "", innerException))
                    .Throws(new MapOrchestrationDependencyException(message: "", innerException))
                    .Throws(new MapOrchestrationServiceException(message: "", innerException))
                    .Throws(new OperationCanceledException());

            // when
            async Task InitializeAsync() =>
                await mapLibreWebMapRenderer.InitializeAsync(new MapState(), TestContext.Current.CancellationToken);

            var validationException =
                await Assert.ThrowsAsync<MapLibreWebMapRendererValidationException>(InitializeAsync);

            var dependencyException =
                await Assert.ThrowsAsync<MapLibreWebMapRendererDependencyException>(InitializeAsync);

            var serviceException =
                await Assert.ThrowsAsync<MapLibreWebMapRendererServiceException>(InitializeAsync);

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
            MapLibreWebMapRendererConfiguration noConfiguration = null;
            IJSRuntime jsRuntime = new Mock<IJSRuntime>().Object;

            // when
            Action createAction = () => new MapLibreWebMapRenderer(noConfiguration, jsRuntime);

            // then
            createAction.Should().Throw<ArgumentNullException>();
        }

        [Fact]
        public void ShouldThrowArgumentNullExceptionIfJavaScriptRuntimeIsNull()
        {
            // given
            var configuration = new MapLibreWebMapRendererConfiguration();
            IJSRuntime noJSRuntime = null;

            // when
            Action createAction = () => new MapLibreWebMapRenderer(configuration, noJSRuntime);

            // then
            createAction.Should().Throw<ArgumentNullException>();
        }

        private MapLibreWebMapRenderer CreateRenderer() =>
            new MapLibreWebMapRenderer(this.mapOrchestrationServiceMock.Object);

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
