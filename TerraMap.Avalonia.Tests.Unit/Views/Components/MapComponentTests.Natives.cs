// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Platform;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Avalonia.Views.Bases;
using TerraMap.Avalonia.Views.Components;
using TerraMap.Views.Models.Components;

namespace TerraMap.Avalonia.Tests.Unit.Views.Components
{
    public partial class MapComponentTests
    {
        [AvaloniaFact]
        public void ShouldShowNativeRenderer()
        {
            // given
            var nativeMapRendererMock = new Mock<INativeMapRenderer>();
            MapComponent mapComponent = CreateMapComponent(mapSourceId: "streets");
            mapComponent.Renderer = nativeMapRendererMock.Object;

            // when
            ShowWindow(mapComponent);

            // then
            mapComponent.FindControl<Border>("MapHost").Child.Should().BeOfType<NativeMapBase>();
            mapComponent.FindControl<Border>("AttributionPanel").IsVisible.Should().BeFalse();
            mapComponent.State.Should().Be(ComponentState.Content);
        }

        [AvaloniaFact]
        public void ShouldHideNativeMapIfItFails()
        {
            // given
            var nativeMapRendererMock = new Mock<INativeMapRenderer>();
            MapComponent mapComponent = CreateMapComponent(mapSourceId: "streets");
            mapComponent.Renderer = nativeMapRendererMock.Object;

            nativeMapRendererMock.Setup(renderer =>
                renderer.InitializeAsync(It.IsAny<MapState>(), It.IsAny<CancellationToken>()))
                    .Returns(ValueTask.FromException(new InvalidOperationException()));

            // when
            ShowWindow(mapComponent);

            // then
            mapComponent.State.Should().Be(ComponentState.Error);
            mapComponent.FindControl<TextBlock>("Error").IsVisible.Should().BeTrue();
            mapComponent.FindControl<Border>("MapHost").IsVisible.Should().BeFalse();
        }
    }
}
