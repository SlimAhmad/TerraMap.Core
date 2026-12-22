// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using FluentAssertions;
using Moq;
using TerraMap.Avalonia.Views.Bases;
using TerraMap.Rendering.Raster;
using TerraMap.Rendering.Skia;

namespace TerraMap.Avalonia.Tests.Unit.Views.Bases
{
    public class MapAttributionBaseTests
    {
        [AvaloniaFact]
        public void ShouldShowAttributionsOfRenderer()
        {
            // given
            var canvasMapRendererMock = new Mock<ICanvasMapRenderer>();
            var mapAttributionBase = new MapAttributionBase();
            mapAttributionBase.Renderer = canvasMapRendererMock.Object;

            canvasMapRendererMock.SetupSequence(renderer =>
                renderer.RetrieveAttributionsAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(["first", "second"])
                    .ThrowsAsync(new InvalidOperationException());

            // when
            RaiseInvalidated(canvasMapRendererMock);
            RaiseInvalidated(canvasMapRendererMock);

            // then
            mapAttributionBase.Text.Should().Be("first | second");
        }

        private static void RaiseInvalidated(Mock<ICanvasMapRenderer> canvasMapRendererMock)
        {
            canvasMapRendererMock.Raise(renderer => renderer.Invalidated += null, EventArgs.Empty);
            Dispatcher.UIThread.RunJobs();
        }
    }
}
