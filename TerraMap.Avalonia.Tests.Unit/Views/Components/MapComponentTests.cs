// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Avalonia.Views.Components;
using TerraMap.Rendering.Skia;
using TerraMap.Views.Models.Components;
using TerraMap.Views.Models.Views.MapViews;
using TerraMap.Views.Services.Views.MapViews;

namespace TerraMap.Avalonia.Tests.Unit.Views.Components
{
    public class MapComponentTests
    {
        private readonly Mock<ICanvasMapRenderer> canvasMapRendererMock;
        private readonly Mock<IMapViewService> mapViewServiceMock;

        public MapComponentTests()
        {
            this.canvasMapRendererMock = new Mock<ICanvasMapRenderer>();
            this.mapViewServiceMock = new Mock<IMapViewService>();

            this.canvasMapRendererMock.Setup(renderer =>
                renderer.RetrieveAttributionsAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(["first", "second"]);

            this.mapViewServiceMock.Setup(service =>
                service.RetrieveMapViewAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                    .Returns((string mapSourceId, CancellationToken _) =>
                        ValueTask.FromResult(CreateMapView(mapSourceId)));
        }

        [AvaloniaFact]
        public void ShouldShowTilesWhenMapIsReady()
        {
            // given
            int readyCount = 0;
            var mapCamera = new MapCamera();
            MapComponent mapComponent = CreateMapComponent(mapSourceId: "streets");
            mapComponent.InitialCamera = mapCamera;
            mapComponent.Ready += (_, _) => readyCount++;

            // when
            ShowWindow(mapComponent);

            // then
            readyCount.Should().Be(1);
            mapComponent.State.Should().Be(ComponentState.Content);
            VerifyTilesAdded("streets");

            this.canvasMapRendererMock.Verify(renderer =>
                renderer.InitializeAsync(
                    It.Is<MapState>(mapState => mapState.Camera == mapCamera),
                    It.IsAny<CancellationToken>()),
                        Times.Once);
        }

        [AvaloniaFact]
        public void ShouldShowMapWithoutTilesIfNoMapSourceIdIsSet()
        {
            // given
            MapComponent mapComponent = CreateMapComponent(mapSourceId: null);

            // when
            ShowWindow(mapComponent);

            // then
            mapComponent.State.Should().Be(ComponentState.Content);
            this.mapViewServiceMock.VerifyNoOtherCalls();
        }

        [AvaloniaFact]
        public void ShouldReplaceTilesWhenMapSourceIdChanges()
        {
            // given
            MapComponent mapComponent = CreateMapComponent(mapSourceId: "streets");
            ShowWindow(mapComponent);

            // when
            mapComponent.MapSourceId = "satellite";
            Dispatcher.UIThread.RunJobs();

            // then
            VerifyTilesAdded("satellite");

            this.canvasMapRendererMock.Verify(renderer =>
                renderer.RemoveLayerByIdAsync("streets", It.IsAny<CancellationToken>()),
                    Times.Once);

            this.canvasMapRendererMock.Verify(renderer =>
                renderer.RemoveSourceByIdAsync("streets", It.IsAny<CancellationToken>()),
                    Times.Once);
        }

        [AvaloniaFact]
        public void ShouldShowTilesOfNewRendererWhenRendererChanges()
        {
            // given
            MapComponent mapComponent = CreateMapComponent(mapSourceId: "streets");
            ShowWindow(mapComponent);
            var newCanvasMapRendererMock = new Mock<ICanvasMapRenderer>();

            // when
            mapComponent.Renderer = newCanvasMapRendererMock.Object;
            Dispatcher.UIThread.RunJobs();

            // then
            newCanvasMapRendererMock.Verify(renderer =>
                renderer.AddOrUpdateLayerAsync(
                    It.Is<MapLayer>(mapLayer => mapLayer.Id == "streets"),
                    It.IsAny<CancellationToken>()),
                        Times.Once);

            newCanvasMapRendererMock.Verify(renderer =>
                renderer.RemoveLayerByIdAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()),
                    Times.Never);
        }

        [AvaloniaFact]
        public void ShouldShowCreditsOfRenderer()
        {
            // given
            MapComponent mapComponent = CreateMapComponent(mapSourceId: "streets");
            ShowWindow(mapComponent);

            // when
            this.canvasMapRendererMock.Raise(renderer => renderer.Invalidated += null, EventArgs.Empty);
            Dispatcher.UIThread.RunJobs();

            // then
            mapComponent.FindControl<TextBlock>("Attribution").Text.Should().Be("first | second");
        }

        private MapComponent CreateMapComponent(string mapSourceId)
        {
            return new MapComponent
            {
                Renderer = this.canvasMapRendererMock.Object,
                MapViewService = this.mapViewServiceMock.Object,
                MapSourceId = mapSourceId
            };
        }

        private static void ShowWindow(MapComponent mapComponent)
        {
            var window = new Window
            {
                Width = 400,
                Height = 300,
                Content = mapComponent
            };

            window.Show();
            Dispatcher.UIThread.RunJobs();
        }

        private static MapView CreateMapView(string mapSourceId)
        {
            return new MapView
            {
                Source = new MapSource { Id = mapSourceId },
                Layer = new MapLayer { Id = mapSourceId }
            };
        }

        private void VerifyTilesAdded(string mapSourceId)
        {
            this.canvasMapRendererMock.Verify(renderer =>
                renderer.AddOrUpdateSourceAsync(
                    It.Is<MapSource>(mapSource => mapSource.Id == mapSourceId),
                    It.IsAny<CancellationToken>()),
                        Times.Once);

            this.canvasMapRendererMock.Verify(renderer =>
                renderer.AddOrUpdateLayerAsync(
                    It.Is<MapLayer>(mapLayer => mapLayer.Id == mapSourceId),
                    It.IsAny<CancellationToken>()),
                        Times.Once);
        }
    }
}
