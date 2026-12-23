// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Dispatching;
using Microsoft.Maui.Graphics;
using Moq;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Abstractions.Renderers.Exceptions;
using TerraMap.Maui.Tests.Unit.Dispatchers;
using TerraMap.Maui.Views.Bases;
using TerraMap.Maui.Views.Components;
using TerraMap.Rendering.Skia;
using TerraMap.Views.Models.Components;
using TerraMap.Views.Models.Views.MapViews;
using TerraMap.Views.Services.Views.MapViews;

namespace TerraMap.Maui.Tests.Unit.Views.Components
{
    public partial class MapComponentTests
    {
        private readonly Mock<INativeMapRenderer> mapRendererMock;
        private readonly Mock<IMapViewService> mapViewServiceMock;

        public MapComponentTests()
        {
            DispatcherProvider.SetCurrent(new ImmediateDispatcherProvider());
            this.mapRendererMock = new Mock<INativeMapRenderer>();
            this.mapViewServiceMock = new Mock<IMapViewService>();

            this.mapViewServiceMock.Setup(service =>
                service.RetrieveMapViewAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                    .Returns((string mapSourceId, CancellationToken _) =>
                        ValueTask.FromResult(CreateMapView(mapSourceId)));
        }

        [Fact]
        public void ShouldShowTilesWhenMapIsReady()
        {
            // given
            int readyCount = 0;
            var mapCamera = new MapCamera();
            MapComponent mapComponent = CreateMapComponent(mapSourceId: "streets");
            mapComponent.InitialCamera = mapCamera;
            mapComponent.Ready += (_, _) => readyCount++;

            // when
            ShowMap(mapComponent);

            // then
            readyCount.Should().Be(1);
            mapComponent.State.Should().Be(ComponentState.Content);
            VerifyTilesAdded("streets");

            this.mapRendererMock.Verify(renderer =>
                renderer.InitializeAsync(
                    It.Is<MapState>(mapState => mapState.Camera == mapCamera),
                    It.IsAny<CancellationToken>()),
                        Times.Once);
        }

        [Fact]
        public void ShouldShowMapWithoutTilesIfNoMapSourceIdIsSet()
        {
            // given
            MapComponent mapComponent = CreateMapComponent(mapSourceId: null);

            // when
            ShowMap(mapComponent);

            // then
            mapComponent.State.Should().Be(ComponentState.Content);
            this.mapViewServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public void ShouldReplaceTilesWhenMapSourceIdChanges()
        {
            // given
            MapComponent mapComponent = CreateMapComponent(mapSourceId: "streets");
            ShowMap(mapComponent);

            // when
            mapComponent.MapSourceId = "satellite";

            // then
            VerifyTilesAdded("satellite");

            this.mapRendererMock.Verify(renderer =>
                renderer.RemoveLayerByIdAsync("streets", It.IsAny<CancellationToken>()),
                    Times.Once);

            this.mapRendererMock.Verify(renderer =>
                renderer.RemoveSourceByIdAsync("streets", It.IsAny<CancellationToken>()),
                    Times.Once);
        }

        [Fact]
        public void ShouldShowCanvasRendererWithItsCredits()
        {
            // given
            var canvasMapRendererMock = new Mock<ICanvasMapRenderer>();
            var mapComponent = new MapComponent();

            // when
            mapComponent.Renderer = canvasMapRendererMock.Object;

            // then
            mapComponent.FindByName<ContentView>("MapHost").Content.Should().BeOfType<MapBase>()
                .Which.Renderer.Should().BeSameAs(canvasMapRendererMock.Object);

            mapComponent.FindByName<MapAttributionBase>("Attribution").Renderer
                .Should().BeSameAs(canvasMapRendererMock.Object);
        }

        [Fact]
        public void ShouldShowProgressOnlyUntilTilesAreKnown()
        {
            // given
            var mapViewSource = new TaskCompletionSource<MapView>();
            MapComponent mapComponent = CreateMapComponent(mapSourceId: "streets");

            this.mapViewServiceMock.Setup(service =>
                service.RetrieveMapViewAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                    .Returns(new ValueTask<MapView>(mapViewSource.Task));

            ShowMap(mapComponent);
            ActivityIndicator activityIndicator = mapComponent.FindByName<ActivityIndicator>("Loading");
            bool wasVisible = activityIndicator.IsVisible;

            // when
            mapViewSource.SetResult(CreateMapView("streets"));

            // then
            wasVisible.Should().BeTrue();
            
            SpinWait.SpinUntil(() => activityIndicator.IsVisible is false, millisecondsTimeout: 5000)
                .Should().BeTrue();
        }

        [Fact]
        public void ShouldShowErrorIfTilesCannotBeRetrieved()
        {
            // given
            var expectedException = new InvalidOperationException();
            MapComponent mapComponent = CreateMapComponent(mapSourceId: "streets");

            this.mapViewServiceMock.Setup(service =>
                service.RetrieveMapViewAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                    .Throws(expectedException);

            // when . then
            VerifyErrorWhenShown(mapComponent, expectedException);
        }

        [Fact]
        public void ShouldShowErrorIfRendererCannotStart()
        {
            // given
            var expectedException = new InvalidOperationException();
            MapComponent mapComponent = CreateMapComponent(mapSourceId: "streets");

            this.mapRendererMock.Setup(renderer =>
                renderer.InitializeAsync(It.IsAny<MapState>(), It.IsAny<CancellationToken>()))
                    .Throws(expectedException);

            // when . then
            VerifyErrorWhenShown(mapComponent, expectedException);
        }

        [Fact]
        public void ShouldExplainMissingConnectionUntilMapStarts()
        {
            // given
            MapComponent mapComponent = CreateMapComponent(mapSourceId: "streets");
            mapComponent.ConnectionErrorText = "No internet today.";

            this.mapRendererMock.SetupSequence(renderer =>
                renderer.InitializeAsync(It.IsAny<MapState>(), It.IsAny<CancellationToken>()))
                    .Returns(ValueTask.FromException(new ConnectionException()))
                    .Returns(ValueTask.CompletedTask);

            // when
            ShowMap(mapComponent);
            string errorOffline = mapComponent.FindByName<Label>("Error").Text;
            ContentView mapHost = mapComponent.FindByName<ContentView>("MapHost");
            bool isMapVisibleOffline = mapHost.IsVisible;
            mapHost.Content.Frame = new Rect(x: 0, y: 0, width: 500, height: 300);

            // then
            isMapVisibleOffline.Should().BeFalse();
            errorOffline.Should().Be("No internet today.");
            mapComponent.State.Should().Be(ComponentState.Content);
            mapComponent.FindByName<Label>("Error").IsVisible.Should().BeFalse();
            mapHost.IsVisible.Should().BeTrue();
        }

        [Fact]
        public void ShouldShowOtherErrorIfMapFailsOnceConnectionReturns()
        {
            // given
            MapComponent mapComponent = CreateMapComponent(mapSourceId: "streets");
            mapComponent.ErrorText = "No map today.";

            this.mapRendererMock.SetupSequence(renderer =>
                renderer.InitializeAsync(It.IsAny<MapState>(), It.IsAny<CancellationToken>()))
                    .Returns(ValueTask.FromException(new ConnectionException()))
                    .Returns(ValueTask.FromException(new InvalidOperationException()));

            // when
            ShowMap(mapComponent);
            ContentView mapHost = mapComponent.FindByName<ContentView>("MapHost");
            mapHost.Content.Frame = new Rect(x: 0, y: 0, width: 500, height: 300);

            // then
            mapComponent.State.Should().Be(ComponentState.Error);
            mapComponent.FindByName<Label>("Error").Text.Should().Be("No map today.");
        }

        [Fact]
        public void ShouldShowErrorIfRendererIsNotSupported()
        {
            // given
            var actualExceptions = new List<Exception>();
            var mapComponent = new MapComponent();
            mapComponent.Failed += (_, eventArgs) => actualExceptions.Add(eventArgs.Exception);

            // when
            mapComponent.Renderer = new Mock<IMapRenderer>().Object;

            // then
            actualExceptions.Should().ContainSingle().Which.Should().BeOfType<NotSupportedException>();
            mapComponent.State.Should().Be(ComponentState.Error);
        }

        [Fact]
        public void ShouldDescribeMapToScreenReaders()
        {
            // given
            MapComponent mapComponent = CreateMapComponent(mapSourceId: null);
            View mapBase = mapComponent.FindByName<ContentView>("MapHost").Content;
            string defaultDescription = SemanticProperties.GetDescription(mapBase);

            // when
            mapComponent.MapDescription = "Deliveries in Lagos";

            // then
            defaultDescription.Should().Be("Map");
            SemanticProperties.GetDescription(mapBase).Should().Be("Deliveries in Lagos");
        }

        [Fact]
        public void ShouldDescribeLoadingToScreenReaders()
        {
            // given
            MapComponent mapComponent = CreateMapComponent(mapSourceId: null);
            var loading = mapComponent.FindByName<ActivityIndicator>("Loading");

            // when
            mapComponent.LoadingText = "One moment";

            // then
            SemanticProperties.GetDescription(loading).Should().Be("One moment");
        }

        private MapComponent CreateMapComponent(string mapSourceId)
        {
            return new MapComponent
            {
                Renderer = this.mapRendererMock.Object,
                MapViewService = this.mapViewServiceMock.Object,
                MapSourceId = mapSourceId
            };
        }

        private static void ShowMap(MapComponent mapComponent)
        {
            View mapBase = mapComponent.FindByName<ContentView>("MapHost").Content;
            mapBase.Should().BeOfType<NativeMapBase>();
            mapBase.Handler = new Mock<IViewHandler>().Object;
            mapBase.Frame = new Rect(x: 0, y: 0, width: 400, height: 300);
        }

        private static MapView CreateMapView(string mapSourceId)
        {
            return new MapView
            {
                Source = new MapSource { Id = mapSourceId },
                Layer = new MapLayer { Id = mapSourceId }
            };
        }

        private static void VerifyErrorWhenShown(MapComponent mapComponent, Exception expectedException)
        {
            var actualExceptions = new List<Exception>();
            mapComponent.ErrorText = "No map today.";
            mapComponent.Failed += (_, eventArgs) => actualExceptions.Add(eventArgs.Exception);
            ShowMap(mapComponent);
            Label error = mapComponent.FindByName<Label>("Error");
            error.IsVisible.Should().BeTrue();
            error.Text.Should().Be("No map today.");
            mapComponent.State.Should().Be(ComponentState.Error);
            mapComponent.FindByName<ActivityIndicator>("Loading").IsVisible.Should().BeFalse();
            actualExceptions.Should().ContainSingle().Which.Should().BeSameAs(expectedException);
        }

        private void VerifyTilesAdded(string mapSourceId)
        {
            this.mapRendererMock.Verify(renderer =>
                renderer.AddOrUpdateSourceAsync(
                    It.Is<MapSource>(mapSource => mapSource.Id == mapSourceId),
                    It.IsAny<CancellationToken>()),
                        Times.Once);

            this.mapRendererMock.Verify(renderer =>
                renderer.AddOrUpdateLayerAsync(
                    It.Is<MapLayer>(mapLayer => mapLayer.Id == mapSourceId),
                    It.IsAny<CancellationToken>()),
                        Times.Once);
        }

        private sealed class ConnectionException : Exception, IMapRendererConnectionException
        { }
    }
}
