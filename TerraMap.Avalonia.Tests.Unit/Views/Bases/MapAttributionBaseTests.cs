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

namespace TerraMap.Avalonia.Tests.Unit.Views.Bases
{
    public class MapAttributionBaseTests
    {
        [AvaloniaFact]
        public void ShouldShowAttributionsOfRenderer()
        {
            // given
            var rasterMapRendererMock = new Mock<IRasterMapRenderer>();
            var mapAttributionBase = new MapAttributionBase();
            mapAttributionBase.Renderer = rasterMapRendererMock.Object;

            rasterMapRendererMock.SetupSequence(renderer =>
                renderer.RetrieveAttributionsAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(["first", "second"])
                    .ThrowsAsync(new InvalidOperationException());

            // when
            RaiseInvalidated(rasterMapRendererMock);
            RaiseInvalidated(rasterMapRendererMock);

            // then
            mapAttributionBase.Text.Should().Be("first | second");
        }

        private static void RaiseInvalidated(Mock<IRasterMapRenderer> rasterMapRendererMock)
        {
            rasterMapRendererMock.Raise(renderer => renderer.Invalidated += null, EventArgs.Empty);
            Dispatcher.UIThread.RunJobs();
        }
    }
}
