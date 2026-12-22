// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using FluentAssertions;
using Moq;
using SkiaSharp;
using TerraMap.Abstractions.Maps;
using TerraMap.Avalonia.Views.Bases;

namespace TerraMap.Avalonia.Tests.Unit.Views.Bases
{
    public partial class MapBaseTests
    {
        [AvaloniaFact]
        public void ShouldInitializeRendererWhenShown()
        {
            // given
            int readyCount = 0;
            var mapCamera = new MapCamera();
            var cameraConstraints = new CameraConstraints();

            var mapBase = new MapBase
            {
                Renderer = this.rasterMapRendererMock.Object,
                InitialCamera = mapCamera,
                Constraints = cameraConstraints
            };

            mapBase.Ready += (_, _) => readyCount++;

            // when
            ShowWindow(mapBase);

            // then
            readyCount.Should().Be(1);

            this.rasterMapRendererMock.Verify(renderer =>
                renderer.InitializeAsync(
                    It.Is<MapState>(mapState =>
                        mapState.Camera == mapCamera
                            && mapState.Constraints == cameraConstraints
                            && mapState.Viewport.Width == Width
                            && mapState.Viewport.Height == Height
                            && mapState.Viewport.PixelRatio == 1),
                    It.IsAny<CancellationToken>()),
                        Times.Once);
        }

        [AvaloniaFact]
        public void ShouldResizeRendererWhenWindowIsResized()
        {
            // given
            var mapBase = new MapBase();
            mapBase.Renderer = this.rasterMapRendererMock.Object;
            Window window = ShowWindow(mapBase);

            // when
            window.Width = 500;
            Dispatcher.UIThread.RunJobs();

            // then
            VerifyInitialization(Times.Once());

            this.rasterMapRendererMock.Verify(renderer =>
                renderer.ResizeAsync(
                    It.Is<MapViewport>(mapViewport => mapViewport.Width == 500 && mapViewport.Height == Height),
                    It.IsAny<CancellationToken>()),
                        Times.Once);
        }

        [AvaloniaFact]
        public void ShouldInitializeRendererThatIsSetLater()
        {
            // given
            var mapBase = new MapBase();
            ShowWindow(mapBase);
            VerifyInitialization(Times.Never());

            // when
            mapBase.Renderer = this.rasterMapRendererMock.Object;

            // then
            VerifyInitialization(Times.Once());
        }

        [AvaloniaFact]
        public void ShouldDrawMapOnCanvasOfAvalonia()
        {
            // given
            var mapBase = new MapBase();
            mapBase.Renderer = this.rasterMapRendererMock.Object;
            Window window = ShowWindow(mapBase);

            // when
            SKColor actualColor = GetCenterColor(window);

            // then
            actualColor.Should().Be(SKColors.Red);
        }

        [AvaloniaFact]
        public void ShouldDrawAgainWhenRendererIsInvalidated()
        {
            // given
            var mapBase = new MapBase();
            mapBase.Renderer = this.rasterMapRendererMock.Object;
            Window window = ShowWindow(mapBase);
            GetCenterColor(window);
            this.rasterMapRendererMock.Invocations.Clear();

            // when
            this.rasterMapRendererMock.Raise(renderer => renderer.Invalidated += null, EventArgs.Empty);
            Dispatcher.UIThread.RunJobs();
            GetCenterColor(window);

            // then
            this.rasterMapRendererMock.Verify(renderer =>
                renderer.DrawAsync(It.IsAny<SKCanvas>(), It.IsAny<CancellationToken>()),
                    Times.AtLeastOnce);
        }

        [AvaloniaFact]
        public void ShouldReportFailureOfRenderer()
        {
            // given
            var expectedException = new InvalidOperationException(Guid.NewGuid().ToString());
            var actualExceptions = new List<Exception>();
            var mapBase = new MapBase();
            mapBase.Renderer = this.rasterMapRendererMock.Object;
            mapBase.Failed += (_, eventArgs) => actualExceptions.Add(eventArgs.Exception);

            this.rasterMapRendererMock.Setup(renderer =>
                renderer.InitializeAsync(It.IsAny<MapState>(), It.IsAny<CancellationToken>()))
                    .Throws(expectedException);

            // when
            ShowWindow(mapBase);

            // then
            actualExceptions.Should().NotBeEmpty();
            actualExceptions.Should().AllSatisfy(exception => exception.Should().BeSameAs(expectedException));
        }

        [AvaloniaFact]
        public void ShouldStopListeningToRendererWhenClosed()
        {
            // given
            var mapBase = new MapBase();
            mapBase.Renderer = this.rasterMapRendererMock.Object;
            Window window = ShowWindow(mapBase);

            // when
            window.Close();
            Dispatcher.UIThread.RunJobs();

            // then
            this.rasterMapRendererMock.VerifyRemove(renderer =>
                renderer.Invalidated -= It.IsAny<EventHandler>(),
                    Times.Once);
        }
    }
}
