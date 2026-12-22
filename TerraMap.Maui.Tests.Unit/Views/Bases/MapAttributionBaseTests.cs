// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using FluentAssertions;
using Microsoft.Maui.Dispatching;
using Moq;
using TerraMap.Maui.Tests.Unit.Dispatchers;
using TerraMap.Maui.Views.Bases;
using TerraMap.Rendering.Skia;

namespace TerraMap.Maui.Tests.Unit.Views.Bases
{
    public class MapAttributionBaseTests
    {
        [Fact]
        public void ShouldShowAttributionsOfRenderer()
        {
            // given
            DispatcherProvider.SetCurrent(new ImmediateDispatcherProvider());
            var canvasMapRendererMock = new Mock<ICanvasMapRenderer>();
            var mapAttributionBase = new MapAttributionBase();
            mapAttributionBase.Renderer = canvasMapRendererMock.Object;

            canvasMapRendererMock.SetupSequence(renderer =>
                renderer.RetrieveAttributionsAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(["first", "second"])
                    .ThrowsAsync(new InvalidOperationException());

            // when
            canvasMapRendererMock.Raise(renderer => renderer.Invalidated += null, EventArgs.Empty);
            canvasMapRendererMock.Raise(renderer => renderer.Invalidated += null, EventArgs.Empty);

            // then
            mapAttributionBase.Text.Should().Be("first | second");
        }
    }
}
