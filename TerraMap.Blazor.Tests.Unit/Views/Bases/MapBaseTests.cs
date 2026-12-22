// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Bunit;
using FluentAssertions;
using Microsoft.AspNetCore.Components;
using Moq;
using TerraMap.Abstractions.Maps;
using TerraMap.Blazor.Views.Bases;

namespace TerraMap.Blazor.Tests.Unit.Views.Bases
{
    public class MapBaseTests : BunitContext
    {
        private readonly Mock<IWebMapRenderer> webMapRendererMock;

        public MapBaseTests() =>
            this.webMapRendererMock = new Mock<IWebMapRenderer>();

        [Fact]
        public void ShouldStartRendererOnlyOnceInElement()
        {
            // given
            var calls = new List<string>();
            var inputMapCamera = new MapCamera();
            var inputConstraints = new CameraConstraints();
            MapState actualMapState = null;

            this.webMapRendererMock.Setup(renderer =>
                renderer.AttachAsync(It.IsAny<ElementReference>(), It.IsAny<CancellationToken>()))
                    .Callback(() => calls.Add("attach"));

            this.webMapRendererMock.Setup(renderer =>
                renderer.InitializeAsync(It.IsAny<MapState>(), It.IsAny<CancellationToken>()))
                    .Callback((MapState mapState, CancellationToken _) =>
                    {
                        calls.Add("initialize");
                        actualMapState = mapState;
                    });

            // when
            IRenderedComponent<MapBase> renderedMapBase = Render<MapBase>(parameters => parameters
                .Add(mapBase => mapBase.Renderer, this.webMapRendererMock.Object)
                .Add(mapBase => mapBase.InitialCamera, inputMapCamera)
                .Add(mapBase => mapBase.Constraints, inputConstraints)
                .Add(mapBase => mapBase.Ready, () => calls.Add("ready")));

            renderedMapBase.Render();

            // then
            calls.Should().Equal("attach", "initialize", "ready");
            actualMapState.Camera.Should().BeSameAs(inputMapCamera);
            actualMapState.Constraints.Should().BeSameAs(inputConstraints);
        }

        [Fact]
        public void ShouldStartNewRendererIfRendererChanges()
        {
            // given
            var newWebMapRendererMock = new Mock<IWebMapRenderer>();

            IRenderedComponent<MapBase> renderedMapBase = Render<MapBase>(parameters => parameters
                .Add(mapBase => mapBase.Renderer, this.webMapRendererMock.Object));

            // when
            renderedMapBase.Render(parameters => parameters
                .Add(mapBase => mapBase.Renderer, newWebMapRendererMock.Object));

            // then
            newWebMapRendererMock.Verify(renderer =>
                renderer.InitializeAsync(It.IsAny<MapState>(), It.IsAny<CancellationToken>()),
                    Times.Once);
        }

        [Fact]
        public void ShouldReportFailureOfRenderer()
        {
            // given
            var expectedException = new Exception();
            Exception actualException = null;
            bool isReady = false;

            this.webMapRendererMock.Setup(renderer =>
                renderer.InitializeAsync(It.IsAny<MapState>(), It.IsAny<CancellationToken>()))
                    .Returns(ValueTask.FromException(expectedException));

            // when
            Render<MapBase>(parameters => parameters
                .Add(mapBase => mapBase.Renderer, this.webMapRendererMock.Object)
                .Add(mapBase => mapBase.Ready, () => isReady = true)
                .Add(mapBase => mapBase.Failed, exception => actualException = exception));

            // then
            actualException.Should().BeSameAs(expectedException);
            isReady.Should().BeFalse();
        }

        [Fact]
        public void ShouldRenderElementWithClassAndAttributes()
        {
            // given . when
            IRenderedComponent<MapBase> renderedMapBase = Render<MapBase>(parameters => parameters
                .Add(mapBase => mapBase.CssClass, "fleet-map")
                .AddUnmatched("aria-label", "Map of the fleet"));

            // then
            renderedMapBase.Find("div.terramap-map.fleet-map")
                .GetAttribute("aria-label")
                    .Should().Be("Map of the fleet");
        }
    }
}
