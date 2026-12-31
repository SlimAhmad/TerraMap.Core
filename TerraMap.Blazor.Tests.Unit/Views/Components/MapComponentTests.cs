// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using AngleSharp.Dom;
using Bunit;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Blazor.Models.Renderers;
using TerraMap.Blazor.Views.Bases;
using TerraMap.Blazor.Views.Components;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Configurations;
using TerraMap.Views.Models.Components;
using TerraMap.Views.Models.Views.MapViews;
using TerraMap.Views.Services.Views.MapViews;

namespace TerraMap.Blazor.Tests.Unit.Views.Components
{
    public class MapComponentTests : BunitContext
    {
        private readonly Mock<IWebMapRenderer> webMapRendererMock;
        private readonly Mock<IMapViewService> mapViewServiceMock;

        public MapComponentTests()
        {
            this.webMapRendererMock = new Mock<IWebMapRenderer>();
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
            var inputMapCamera = new MapCamera();

            // when
            IRenderedComponent<MapComponent> renderedMapComponent = RenderMapComponent(
                mapSourceId: "streets",
                parameters => parameters
                    .Add(mapComponent => mapComponent.InitialCamera, inputMapCamera)
                    .Add(mapComponent => mapComponent.Ready, () => readyCount++));

            // then
            readyCount.Should().Be(1);
            renderedMapComponent.Instance.State.Should().Be(ComponentState.Content);
            VerifyTilesAdded(this.webMapRendererMock, mapSourceId: "streets");

            this.webMapRendererMock.Verify(renderer =>
                renderer.InitializeAsync(
                    It.Is<MapState>(mapState => mapState.Camera == inputMapCamera),
                    It.IsAny<CancellationToken>()),
                        Times.Once);
        }

        [Fact]
        public void ShouldShowMapWithoutTilesIfNoMapSourceIdIsSet()
        {
            // given . when
            IRenderedComponent<MapComponent> renderedMapComponent = RenderMapComponent(mapSourceId: null);

            // then
            renderedMapComponent.Instance.State.Should().Be(ComponentState.Content);
            this.mapViewServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public void ShouldReplaceTilesWhenMapSourceIdChanges()
        {
            // given
            IRenderedComponent<MapComponent> renderedMapComponent = RenderMapComponent(mapSourceId: "streets");

            // when
            renderedMapComponent.Render(parameters => parameters
                .Add(mapComponent => mapComponent.MapSourceId, "satellite"));

            // then
            VerifyTilesAdded(this.webMapRendererMock, mapSourceId: "satellite");

            this.webMapRendererMock.Verify(renderer =>
                renderer.RemoveLayerByIdAsync("streets", It.IsAny<CancellationToken>()),
                    Times.Once);

            this.webMapRendererMock.Verify(renderer =>
                renderer.RemoveSourceByIdAsync("streets", It.IsAny<CancellationToken>()),
                    Times.Once);
        }

        [Fact]
        public void ShouldShowTilesOfNewRendererWhenRendererChanges()
        {
            // given
            var newWebMapRendererMock = new Mock<IWebMapRenderer>();
            IRenderedComponent<MapComponent> renderedMapComponent = RenderMapComponent(mapSourceId: "streets");

            // when
            renderedMapComponent.Render(parameters => parameters
                .Add(mapComponent => mapComponent.Renderer, newWebMapRendererMock.Object));

            // then
            VerifyTilesAdded(newWebMapRendererMock, mapSourceId: "streets");

            newWebMapRendererMock.Verify(renderer =>
                renderer.RemoveLayerByIdAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()),
                    Times.Never);
        }

        [Fact]
        public void ShouldRenderChildContentAndAttributesOfMap()
        {
            // given . when
            IRenderedComponent<MapComponent> renderedMapComponent = RenderMapComponent(
                mapSourceId: null,
                parameters => parameters
                    .AddChildContent("<button>Legend</button>")
                    .AddUnmatched("aria-label", "Map of the fleet"));

            // then
            renderedMapComponent.Find("button").TextContent.Should().Be("Legend");

            renderedMapComponent.Find(".terramap-map").GetAttribute("aria-label")
                .Should().Be("Map of the fleet");
        }

        [Fact]
        public void ShouldPassStartedRendererToOverlays()
        {
            // given
            var mapAnchor = new MapAnchor();
            mapAnchor.Coordinate = new Coordinate();

            // when
            RenderMapComponent(
                mapSourceId: null,
                parameters => parameters.AddChildContent<OverlayBase>(overlayParameters =>
                    overlayParameters.Add(overlayBase => overlayBase.Anchor, mapAnchor)));

            // then
            this.webMapRendererMock.Verify(renderer =>
                renderer.AddOrUpdateOverlayAsync(It.IsAny<WebMapOverlay>(), It.IsAny<CancellationToken>()),
                    Times.Once);
        }

        [Fact]
        public void ShouldShowProgressOnlyUntilTilesAreKnown()
        {
            // given
            var mapViewSource = new TaskCompletionSource<MapView>();

            this.mapViewServiceMock.Setup(service =>
                service.RetrieveMapViewAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                    .Returns(new ValueTask<MapView>(mapViewSource.Task));

            IRenderedComponent<MapComponent> renderedMapComponent = RenderMapComponent(mapSourceId: "streets");
            int progressCount = renderedMapComponent.FindAll("progress").Count;

            // when
            mapViewSource.SetResult(CreateMapView("streets"));

            // then
            progressCount.Should().Be(1);

            renderedMapComponent.WaitForAssertion(() =>
                renderedMapComponent.FindAll("progress").Should().BeEmpty());
        }

        [Fact]
        public void ShouldShowErrorIfTilesCannotBeRetrieved()
        {
            // given
            var expectedException = new InvalidOperationException();

            this.mapViewServiceMock.Setup(service =>
                service.RetrieveMapViewAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                    .Throws(expectedException);

            // when . then
            VerifyErrorWhenRendered(expectedException);
        }

        [Fact]
        public void ShouldShowErrorIfRendererCannotStart()
        {
            // given
            var expectedException = new InvalidOperationException();

            this.webMapRendererMock.Setup(renderer =>
                renderer.InitializeAsync(It.IsAny<MapState>(), It.IsAny<CancellationToken>()))
                    .Returns(ValueTask.FromException(expectedException));

            // when . then
            VerifyErrorWhenRendered(expectedException);
        }

        [Fact]
        public void ShouldCreateRendererForClient()
        {
            // given
            JSInterop.Mode = JSRuntimeMode.Loose;
            var terraMapClient = new TerraMapClient(new TerraMapConfiguration());

            // when
            IRenderedComponent<MapComponent> renderedMapComponent = Render<MapComponent>(parameters =>
                parameters.Add(mapComponent => mapComponent.TerraMapClient, terraMapClient));

            IWebMapRenderer createdRenderer = renderedMapComponent.Instance.Renderer;
            renderedMapComponent.Render();

            // then
            createdRenderer.Should().BeOfType<MapLibreWebMapRenderer>();
            renderedMapComponent.Instance.Renderer.Should().BeSameAs(createdRenderer);
            renderedMapComponent.Instance.MapViewService.Should().NotBeNull();
            renderedMapComponent.Instance.MapSourceId.Should().NotBeNull();
        }

        [Fact]
        public void ShouldReplaceRendererWhenClientChanges()
        {
            // given
            JSInterop.Mode = JSRuntimeMode.Loose;

            IRenderedComponent<MapComponent> renderedMapComponent = Render<MapComponent>(parameters =>
                parameters.Add(
                    mapComponent => mapComponent.TerraMapClient,
                    new TerraMapClient(new TerraMapConfiguration())));

            IWebMapRenderer replacedRenderer = renderedMapComponent.Instance.Renderer;

            // when
            renderedMapComponent.Render(parameters =>
                parameters.Add(
                    mapComponent => mapComponent.TerraMapClient,
                    new TerraMapClient(new TerraMapConfiguration())));

            // then
            renderedMapComponent.Instance.Renderer.Should().NotBeNull();
            renderedMapComponent.Instance.Renderer.Should().NotBeSameAs(replacedRenderer);
        }

        private IRenderedComponent<MapComponent> RenderMapComponent(
            string mapSourceId,
            Action<ComponentParameterCollectionBuilder<MapComponent>> addParameters = null)
        {
            return Render<MapComponent>(parameters =>
            {
                parameters
                    .Add(mapComponent => mapComponent.Renderer, this.webMapRendererMock.Object)
                    .Add(mapComponent => mapComponent.MapViewService, this.mapViewServiceMock.Object)
                    .Add(mapComponent => mapComponent.MapSourceId, mapSourceId);

                addParameters?.Invoke(parameters);
            });
        }

        private static MapView CreateMapView(string mapSourceId)
        {
            return new MapView
            {
                Source = new MapSource { Id = mapSourceId },
                Layer = new MapLayer { Id = mapSourceId }
            };
        }

        private void VerifyErrorWhenRendered(Exception expectedException)
        {
            Exception actualException = null;

            IRenderedComponent<MapComponent> renderedMapComponent = RenderMapComponent(
                mapSourceId: "streets",
                parameters => parameters
                    .Add(mapComponent => mapComponent.ErrorText, "No map today.")
                    .Add(mapComponent => mapComponent.Failed, exception => actualException = exception));

            IElement error = renderedMapComponent.Find("[role=alert]");
            error.TextContent.Should().Be("No map today.");
            renderedMapComponent.FindAll("progress").Should().BeEmpty();
            renderedMapComponent.Instance.State.Should().Be(ComponentState.Error);
            actualException.Should().BeSameAs(expectedException);
        }

        private static void VerifyTilesAdded(Mock<IWebMapRenderer> rendererMock, string mapSourceId)
        {
            rendererMock.Verify(renderer =>
                renderer.AddOrUpdateSourceAsync(
                    It.Is<MapSource>(mapSource => mapSource.Id == mapSourceId),
                    It.IsAny<CancellationToken>()),
                        Times.Once);

            rendererMock.Verify(renderer =>
                renderer.AddOrUpdateLayerAsync(
                    It.Is<MapLayer>(mapLayer => mapLayer.Id == mapSourceId),
                    It.IsAny<CancellationToken>()),
                        Times.Once);
        }
    }
}
