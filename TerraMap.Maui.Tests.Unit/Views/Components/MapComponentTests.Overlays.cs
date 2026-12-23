// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using FluentAssertions;
using Microsoft.Maui.Controls;
using Moq;
using TerraMap.Abstractions.Renderers;
using TerraMap.Maui.Views.Bases;
using TerraMap.Maui.Views.Components;

namespace TerraMap.Maui.Tests.Unit.Views.Components
{
    public partial class MapComponentTests
    {
        [Fact]
        public void ShouldPassStartedRendererToOverlays()
        {
            // given
            IOverlayMapRenderer overlayMapRenderer = this.mapRendererMock.As<IOverlayMapRenderer>().Object;
            MapComponent mapComponent = CreateMapComponent(mapSourceId: null);
            var firstOverlay = new OverlayBase();
            var secondOverlay = new OverlayBase();
            var grid = new Grid();
            grid.Children.Add(firstOverlay);
            mapComponent.Children.Add(grid);
            IOverlayMapRenderer earlyRenderer = firstOverlay.Renderer;

            // when
            ShowMap(mapComponent);
            mapComponent.Children.Add(secondOverlay);

            // then
            earlyRenderer.Should().BeNull();
            firstOverlay.Renderer.Should().BeSameAs(overlayMapRenderer);
            secondOverlay.Renderer.Should().BeSameAs(overlayMapRenderer);
        }

        [Fact]
        public void ShouldTakeRendererFromOverlayThatLeavesMap()
        {
            // given
            this.mapRendererMock.As<IOverlayMapRenderer>();
            MapComponent mapComponent = CreateMapComponent(mapSourceId: null);
            var overlayBase = new OverlayBase();
            mapComponent.Children.Add(overlayBase);
            ShowMap(mapComponent);

            // when
            mapComponent.Children.Remove(overlayBase);

            // then
            overlayBase.Renderer.Should().BeNull();
        }

        [Fact]
        public void ShouldTakeRendererFromOverlaysWhenMapLosesIt()
        {
            // given
            this.mapRendererMock.As<IOverlayMapRenderer>();
            MapComponent mapComponent = CreateMapComponent(mapSourceId: null);
            var overlayBase = new OverlayBase();
            mapComponent.Children.Add(overlayBase);
            ShowMap(mapComponent);

            // when
            mapComponent.Renderer = null;

            // then
            overlayBase.Renderer.Should().BeNull();
        }
    }
}
