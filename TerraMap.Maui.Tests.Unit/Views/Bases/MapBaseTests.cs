// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Maui.Dispatching;
using Moq;
using SkiaSharp;
using SkiaSharp.Views.Maui;
using TerraMap.Abstractions.Maps;
using TerraMap.Maui.Tests.Unit.Dispatchers;
using TerraMap.Maui.Views.Bases;
using TerraMap.Rendering.Skia;

namespace TerraMap.Maui.Tests.Unit.Views.Bases
{
    public class MapBaseTests
    {
        private const int Width = 400;
        private const int Height = 300;
        private const int PixelRatio = 2;

        // A map waits for a possible second tap before it reports a tap.
        private static readonly TimeSpan tapTime = TimeSpan.FromMilliseconds(500);

        private readonly Mock<ICanvasMapRenderer> canvasMapRendererMock;

        public MapBaseTests()
        {
            DispatcherProvider.SetCurrent(new ImmediateDispatcherProvider());
            this.canvasMapRendererMock = new Mock<ICanvasMapRenderer>();

            this.canvasMapRendererMock.Setup(renderer =>
                renderer.DrawAsync(It.IsAny<SKCanvas>(), It.IsAny<CancellationToken>()))
                    .Returns((SKCanvas canvas, CancellationToken _) =>
                    {
                        using var paint = new SKPaint();
                        paint.Color = SKColors.Red;
                        canvas.DrawRect(x: 0, y: 0, w: Width, h: Height, paint);

                        return ValueTask.CompletedTask;
                    });
        }

        [Fact]
        public void ShouldInitializeRendererWhenPainted()
        {
            // given
            int readyCount = 0;
            var mapCamera = new MapCamera();
            var cameraConstraints = new CameraConstraints();
            TestMapBase mapBase = CreateMapBase();
            mapBase.InitialCamera = mapCamera;
            mapBase.Constraints = cameraConstraints;
            mapBase.Ready += (_, _) => readyCount++;

            // when
            mapBase.Paint();
            mapBase.Paint();

            // then
            readyCount.Should().Be(1);

            this.canvasMapRendererMock.Verify(renderer =>
                renderer.InitializeAsync(
                    It.Is<MapState>(mapState =>
                        mapState.Camera == mapCamera
                            && mapState.Constraints == cameraConstraints
                            && mapState.Viewport.Width == Width
                            && mapState.Viewport.Height == Height
                            && mapState.Viewport.PixelRatio == PixelRatio),
                    It.IsAny<CancellationToken>()),
                        Times.Once);
        }

        [Fact]
        public void ShouldResizeRendererWhenSizeChanges()
        {
            // given
            TestMapBase mapBase = CreateMapBase();
            mapBase.Paint();

            // when
            mapBase.SetSize(width: 500, Height);
            mapBase.Paint();

            // then
            this.canvasMapRendererMock.Verify(renderer =>
                renderer.ResizeAsync(
                    It.Is<MapViewport>(mapViewport => mapViewport.Width == 500 && mapViewport.Height == Height),
                    It.IsAny<CancellationToken>()),
                        Times.Once);
        }

        [Fact]
        public async Task ShouldPaintFrameOfRendererInPixelsAsync()
        {
            // given
            TestMapBase mapBase = CreateMapBase();
            mapBase.Paint();

            // when . then
            await WaitUntilAsync(() => mapBase.Paint() == SKColors.Red);
        }

        [Fact]
        public void ShouldReportFailureOfRenderer()
        {
            // given
            var expectedException = new InvalidOperationException();
            var actualExceptions = new ConcurrentQueue<Exception>();
            TestMapBase mapBase = CreateMapBase();
            mapBase.Failed += (_, eventArgs) => actualExceptions.Enqueue(eventArgs.Exception);

            this.canvasMapRendererMock.Setup(renderer =>
                renderer.InitializeAsync(It.IsAny<MapState>(), It.IsAny<CancellationToken>()))
                    .Throws(expectedException);

            // when
            mapBase.Paint();

            // then
            actualExceptions.Should().ContainSingle().Which.Should().BeSameAs(expectedException);
        }

        [Fact]
        public async Task ShouldDrawAgainWhenRendererIsInvalidatedAsync()
        {
            // given
            TestMapBase mapBase = CreateMapBase();
            mapBase.Paint();
            await WaitUntilAsync(() => mapBase.Paint() == SKColors.Red);
            this.canvasMapRendererMock.Invocations.Clear();

            // when
            this.canvasMapRendererMock.Raise(renderer => renderer.Invalidated += null, EventArgs.Empty);

            // then
            await WaitUntilAsync(() => this.canvasMapRendererMock.Invocations.Count > 0);

            this.canvasMapRendererMock.Verify(renderer =>
                renderer.DrawAsync(It.IsAny<SKCanvas>(), It.IsAny<CancellationToken>()),
                    Times.AtLeastOnce);
        }

        [Fact]
        public void ShouldStopListeningToRendererWhenItIsRemoved()
        {
            // given
            TestMapBase mapBase = CreateMapBase();

            // when
            mapBase.Renderer = null;

            // then
            this.canvasMapRendererMock.VerifyRemove(renderer =>
                renderer.Invalidated -= It.IsAny<EventHandler>(),
                    Times.Once);
        }

        [Fact]
        public async Task ShouldPanAndTapMapInDeviceIndependentPixelsAsync()
        {
            // given
            TestMapBase mapBase = CreateMapBase();
            mapBase.Paint();

            // when
            mapBase.RaiseTouch(SKTouchAction.Pressed, x: 200, y: 200);
            mapBase.RaiseTouch(SKTouchAction.Moved, x: 260, y: 160);
            mapBase.RaiseTouch(SKTouchAction.Released, x: 260, y: 160);
            mapBase.RaiseTouch(SKTouchAction.Pressed, x: 80, y: 60);
            mapBase.RaiseTouch(SKTouchAction.Released, x: 80, y: 60);
            mapBase.RaiseTouch(SKTouchAction.Pressed, x: 10, y: 10);
            mapBase.RaiseTouch(SKTouchAction.Cancelled, x: 10, y: 10);
            mapBase.RaiseTouch(SKTouchAction.Released, x: 10, y: 10);
            await Task.Delay(tapTime);

            // then
            this.canvasMapRendererMock.Verify(renderer =>
                renderer.PanAsync(30, -20, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.canvasMapRendererMock.Verify(renderer =>
                renderer.TapAsync(new ScreenPoint(40, 30), It.IsAny<CancellationToken>()),
                    Times.Once);

            this.canvasMapRendererMock.Verify(renderer =>
                renderer.TapAsync(It.IsAny<ScreenPoint>(), It.IsAny<CancellationToken>()),
                    Times.Once);
        }

        [Fact]
        public void ShouldTurnMapWhenDraggedWithRightButton()
        {
            // given
            TestMapBase mapBase = CreateMapBase();
            mapBase.Paint();

            // when
            mapBase.RaiseTouch(SKTouchAction.Pressed, x: 200, y: 200, mouseButton: SKMouseButton.Right);
            mapBase.RaiseTouch(SKTouchAction.Moved, x: 260, y: 160, mouseButton: SKMouseButton.Right);
            mapBase.RaiseTouch(SKTouchAction.Released, x: 260, y: 160, mouseButton: SKMouseButton.Right);

            // then
            this.canvasMapRendererMock.Verify(renderer =>
                renderer.RotateAsync(new ScreenPoint(100, 100), 24, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.canvasMapRendererMock.Verify(renderer =>
                renderer.TapAsync(It.IsAny<ScreenPoint>(), It.IsAny<CancellationToken>()),
                    Times.Never);
        }

        [Fact]
        public void ShouldZoomMapWhenWheelTurns()
        {
            // given
            TestMapBase mapBase = CreateMapBase();
            mapBase.Paint();

            // when
            mapBase.RaiseTouch(SKTouchAction.WheelChanged, x: 80, y: 100, wheelDelta: 120);

            // then
            this.canvasMapRendererMock.Verify(renderer =>
                renderer.ZoomAsync(new ScreenPoint(40, 50), 0.5, It.IsAny<CancellationToken>()),
                    Times.Once);
        }

        private TestMapBase CreateMapBase()
        {
            var mapBase = new TestMapBase();
            mapBase.Renderer = this.canvasMapRendererMock.Object;
            mapBase.SetSize(Width, Height);

            return mapBase;
        }

        private static async Task WaitUntilAsync(Func<bool> condition)
        {
            using var timeoutTokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(seconds: 10));

            while (condition() is false)
            {
                await Task.Delay(millisecondsDelay: 10, timeoutTokenSource.Token);
            }
        }

        private class TestMapBase : MapBase
        {
            public void SetSize(double width, double height) =>
                Frame = new Microsoft.Maui.Graphics.Rect(x: 0, y: 0, width, height);

            public SKColor Paint()
            {
                var imageInfo = new SKImageInfo((int)Width * PixelRatio, (int)Height * PixelRatio);
                using var bitmap = new SKBitmap(imageInfo);
                using var surface = SKSurface.Create(imageInfo, bitmap.GetPixels(), bitmap.RowBytes);
                OnPaintSurface(new SKPaintSurfaceEventArgs(surface, imageInfo));
                surface.Flush();

                return bitmap.GetPixel(imageInfo.Width - 1, imageInfo.Height - 1);
            }

            public void RaiseTouch(
                SKTouchAction touchAction,
                float x,
                float y,
                int wheelDelta = 0,
                SKMouseButton mouseButton = SKMouseButton.Left)
            {
                OnTouch(new SKTouchEventArgs(
                    id: 1,
                    touchAction,
                    mouseButton,
                    SKTouchDeviceType.Touch,
                    new SKPoint(x, y),
                    inContact: true,
                    wheelDelta));
            }
        }
    }
}
