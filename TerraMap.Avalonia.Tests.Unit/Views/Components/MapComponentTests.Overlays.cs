// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Renderers;
using TerraMap.Avalonia.Views.Bases;
using TerraMap.Avalonia.Views.Components;

namespace TerraMap.Avalonia.Tests.Unit.Views.Components
{
    public partial class MapComponentTests
    {
        [AvaloniaFact]
        public void ShouldPassStartedRendererToOverlays()
        {
            // given
            MapComponent mapComponent = CreateMapComponent(mapSourceId: null);
            var overlayBase = new OverlayBase();
            var panel = new Panel();
            panel.Children.Add(overlayBase);
            mapComponent.Children.Add(panel);
            IOverlayMapRenderer earlyRenderer = overlayBase.Renderer;

            // when
            ShowWindow(mapComponent);

            // then
            earlyRenderer.Should().BeNull();
            overlayBase.Renderer.Should().BeSameAs(this.canvasMapRendererMock.Object);
        }

        [AvaloniaFact]
        public void ShouldPassNativeRendererToOverlays()
        {
            // given
            var nativeMapRendererMock = new Mock<INativeMapRenderer>();
            nativeMapRendererMock.As<IOverlayMapRenderer>();
            MapComponent mapComponent = CreateMapComponent(mapSourceId: null);
            mapComponent.Renderer = nativeMapRendererMock.Object;
            var overlayBase = new OverlayBase();
            mapComponent.Children.Add(overlayBase);

            // when
            ShowWindow(mapComponent);

            // then
            overlayBase.Renderer.Should().BeSameAs(nativeMapRendererMock.Object);
        }

        [AvaloniaFact]
        public void ShouldTakeRendererFromOverlaysWhenMapLosesIt()
        {
            // given
            MapComponent mapComponent = CreateMapComponent(mapSourceId: null);
            var overlayBase = new OverlayBase();
            mapComponent.Children.Add(overlayBase);
            ShowWindow(mapComponent);

            // when
            mapComponent.Renderer = null;
            Dispatcher.UIThread.RunJobs();

            // then
            overlayBase.Renderer.Should().BeNull();
        }
    }
}
