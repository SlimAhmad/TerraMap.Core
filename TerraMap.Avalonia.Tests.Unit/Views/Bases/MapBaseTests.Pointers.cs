// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Moq;
using TerraMap.Abstractions.Maps;
using TerraMap.Avalonia.Views.Bases;

namespace TerraMap.Avalonia.Tests.Unit.Views.Bases
{
    public partial class MapBaseTests
    {
        // A map waits for a possible second tap before it reports a tap.
        private static readonly TimeSpan tapTime = TimeSpan.FromMilliseconds(500);

        [AvaloniaFact]
        public void ShouldPanMapWhenDragged()
        {
            // given
            Window window = ShowMapWindow();

            // when
            window.MouseDown(new Point(x: 100, y: 100), MouseButton.Left);
            window.MouseMove(new Point(x: 130, y: 80));
            window.MouseMove(new Point(x: 135, y: 90));
            window.MouseUp(new Point(x: 135, y: 90), MouseButton.Left);
            window.MouseMove(new Point(x: 200, y: 200));

            // then
            this.canvasMapRendererMock.Verify(renderer =>
                renderer.PanAsync(30, -20, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.canvasMapRendererMock.Verify(renderer =>
                renderer.PanAsync(5, 10, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyPan(Times.Exactly(callCount: 2));
            VerifyTap(Times.Never());
        }

        [AvaloniaFact]
        public void ShouldTurnMapWhenDraggedWithRightButton()
        {
            // given
            Window window = ShowMapWindow();

            // when
            window.MouseDown(new Point(x: 100, y: 100), MouseButton.Right);
            window.MouseMove(new Point(x: 130, y: 80));
            window.MouseUp(new Point(x: 130, y: 80), MouseButton.Right);
            window.MouseMove(new Point(x: 200, y: 200));

            // then
            this.canvasMapRendererMock.Verify(renderer =>
                renderer.RotateAsync(new ScreenPoint(100, 100), 24, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyPan(Times.Never());
            VerifyTap(Times.Never());
        }

        [AvaloniaFact]
        public async Task ShouldTapMapWhenPointerBarelyMovesAsync()
        {
            // given
            Window window = ShowMapWindow();

            // when
            window.MouseDown(new Point(x: 100, y: 100), MouseButton.Left);
            window.MouseMove(new Point(x: 102, y: 101));
            window.MouseUp(new Point(x: 102, y: 101), MouseButton.Left);
            await Task.Delay(tapTime);

            // then
            this.canvasMapRendererMock.Verify(renderer =>
                renderer.TapAsync(new ScreenPoint(102, 101), It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyPan(Times.Never());
        }

        [AvaloniaFact]
        public void ShouldZoomMapAtPointerWhenWheelTurns()
        {
            // given
            Window window = ShowMapWindow();

            // when
            window.MouseWheel(new Point(x: 40, y: 50), new Vector(x: 0, y: 1));
            window.MouseWheel(new Point(x: 40, y: 50), new Vector(x: 0, y: -2));

            // then
            this.canvasMapRendererMock.Verify(renderer =>
                renderer.ZoomAsync(new ScreenPoint(40, 50), 0.5, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.canvasMapRendererMock.Verify(renderer =>
                renderer.ZoomAsync(new ScreenPoint(40, 50), -1, It.IsAny<CancellationToken>()),
                    Times.Once);
        }

        private Window ShowMapWindow()
        {
            var mapBase = new MapBase();
            mapBase.Renderer = this.canvasMapRendererMock.Object;
            Window window = ShowWindow(mapBase);
            window.CaptureRenderedFrame()?.Dispose();

            return window;
        }
    }
}
