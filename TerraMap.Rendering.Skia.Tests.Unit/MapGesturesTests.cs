// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Moq;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Rendering.Skia.Tests.Unit
{
    public class MapGesturesTests
    {
        private const long FirstPointerId = 7;
        private const long SecondPointerId = 9;
        private readonly Mock<ICanvasMapRenderer> canvasMapRendererMock;
        private readonly MapGestures mapGestures;

        public MapGesturesTests()
        {
            this.canvasMapRendererMock = new Mock<ICanvasMapRenderer>();
            this.mapGestures = new MapGestures();
        }

        [Fact]
        public async Task ShouldPanMapWhenOnePointerMovesAsync()
        {
            // given
            this.mapGestures.Press(FirstPointerId, new ScreenPoint(100, 100));

            // when
            await MoveAsync(FirstPointerId, x: 130, y: 80);
            await MoveAsync(FirstPointerId, x: 131, y: 80);
            await ReleaseAsync(FirstPointerId, x: 131, y: 80);
            await MoveAsync(FirstPointerId, x: 200, y: 200);

            // then
            VerifyPan(deltaX: 30, deltaY: -20);
            VerifyPan(deltaX: 1, deltaY: 0);
            this.canvasMapRendererMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldTapMapWhenPointerBarelyMovesAsync()
        {
            // given
            this.mapGestures.Press(FirstPointerId, new ScreenPoint(100, 100));

            // when
            await MoveAsync(FirstPointerId, x: 102, y: 101);
            await ReleaseAsync(FirstPointerId, x: 102, y: 101);

            // then
            this.canvasMapRendererMock.Verify(renderer =>
                renderer.TapAsync(new ScreenPoint(102, 101), It.IsAny<CancellationToken>()),
                    Times.Once);

            this.canvasMapRendererMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldNotTapMapWhenPointerIsCancelledAsync()
        {
            // given
            this.mapGestures.Press(FirstPointerId, new ScreenPoint(100, 100));

            // when
            await this.mapGestures.TurnWheelAsync(
                this.canvasMapRendererMock.Object,
                new ScreenPoint(40, 50),
                stepCount: -2);

            this.mapGestures.Cancel(FirstPointerId);
            await ReleaseAsync(FirstPointerId, x: 100, y: 100);

            // then
            VerifyZoom(x: 40, y: 50, zoomDelta: -1);
            this.canvasMapRendererMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldZoomMapWhenTwoPointersMoveApartAsync()
        {
            // given
            this.mapGestures.Press(FirstPointerId, new ScreenPoint(100, 100));
            this.mapGestures.Press(SecondPointerId, new ScreenPoint(200, 100));

            // when
            await MoveAsync(SecondPointerId, x: 300, y: 100);

            // then
            VerifyPan(deltaX: 50, deltaY: 0);
            VerifyZoom(x: 200, y: 100, zoomDelta: 1);
            this.canvasMapRendererMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldPanWithoutJumpAndNotTapAfterOneOfTwoPointersIsReleasedAsync()
        {
            // given
            this.mapGestures.Press(FirstPointerId, new ScreenPoint(100, 100));
            this.mapGestures.Press(SecondPointerId, new ScreenPoint(200, 100));
            await MoveAsync(SecondPointerId, x: 300, y: 100);
            this.canvasMapRendererMock.Invocations.Clear();

            // when
            await ReleaseAsync(SecondPointerId, x: 300, y: 100);
            await MoveAsync(FirstPointerId, x: 101, y: 102);
            await ReleaseAsync(FirstPointerId, x: 101, y: 102);

            // then
            VerifyPan(deltaX: 1, deltaY: 2);
            this.canvasMapRendererMock.VerifyNoOtherCalls();
        }

        private ValueTask MoveAsync(long pointerId, double x, double y)
        {
            return this.mapGestures.MoveAsync(
                this.canvasMapRendererMock.Object,
                pointerId,
                new ScreenPoint(x, y));
        }

        private ValueTask ReleaseAsync(long pointerId, double x, double y)
        {
            return this.mapGestures.ReleaseAsync(
                this.canvasMapRendererMock.Object,
                pointerId,
                new ScreenPoint(x, y));
        }

        private void VerifyPan(double deltaX, double deltaY)
        {
            this.canvasMapRendererMock.Verify(renderer =>
                renderer.PanAsync(deltaX, deltaY, It.IsAny<CancellationToken>()),
                    Times.Once);
        }

        private void VerifyZoom(double x, double y, double zoomDelta)
        {
            this.canvasMapRendererMock.Verify(renderer =>
                renderer.ZoomAsync(new ScreenPoint(x, y), zoomDelta, It.IsAny<CancellationToken>()),
                    Times.Once);
        }
    }
}
