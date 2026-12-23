// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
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
        public async Task ShouldZoomMapWithoutTappingWhenPointerTapsTwiceAsync()
        {
            // given
            this.mapGestures.Press(FirstPointerId, new ScreenPoint(100, 100));
            ValueTask firstTapTask = ReleaseAsync(FirstPointerId, x: 100, y: 100);

            // when
            this.mapGestures.Press(SecondPointerId, new ScreenPoint(110, 105));
            await ReleaseAsync(SecondPointerId, x: 110, y: 105);
            await firstTapTask;

            // then
            VerifyZoom(x: 110, y: 105, zoomDelta: 1);
            this.canvasMapRendererMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldZoomMapTwiceWithoutTappingWhenPointerTapsFourTimesAsync()
        {
            // given
            var tapTasks = new List<Task>();

            // when
            for (int tapIndex = 0; tapIndex < 4; tapIndex++)
            {
                this.mapGestures.Press(FirstPointerId, new ScreenPoint(100, 100));
                tapTasks.Add(ReleaseAsync(FirstPointerId, x: 100, y: 100).AsTask());
            }

            await Task.WhenAll(tapTasks);

            // then
            this.canvasMapRendererMock.Verify(renderer =>
                renderer.ZoomAsync(new ScreenPoint(100, 100), 1, It.IsAny<CancellationToken>()),
                    Times.Exactly(2));

            this.canvasMapRendererMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldTapMapTwiceWhenPointerTapsTwoPlacesAsync()
        {
            // given
            this.mapGestures.Press(FirstPointerId, new ScreenPoint(100, 100));
            ValueTask firstTapTask = ReleaseAsync(FirstPointerId, x: 100, y: 100);

            // when
            this.mapGestures.Press(FirstPointerId, new ScreenPoint(200, 100));
            await ReleaseAsync(FirstPointerId, x: 200, y: 100);
            await firstTapTask;

            // then
            VerifyTap(x: 100, y: 100);
            VerifyTap(x: 200, y: 100);
            this.canvasMapRendererMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldTapMapTwiceWhenSecondTapComesLaterAsync()
        {
            // given
            this.mapGestures.Press(FirstPointerId, new ScreenPoint(100, 100));
            await ReleaseAsync(FirstPointerId, x: 100, y: 100);

            // when
            this.mapGestures.Press(FirstPointerId, new ScreenPoint(101, 100));
            await ReleaseAsync(FirstPointerId, x: 101, y: 100);

            // then
            VerifyTap(x: 100, y: 100);
            VerifyTap(x: 101, y: 100);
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

        [Fact]
        public async Task ShouldTurnMapOnlyAfterTwoPointersClearlyTurnAsync()
        {
            // given
            this.mapGestures.Press(FirstPointerId, new ScreenPoint(100, 100));
            this.mapGestures.Press(SecondPointerId, new ScreenPoint(200, 100));

            // when
            await TurnSecondPointerAsync(degrees: 5);
            VerifyRotationCount(0);
            await TurnSecondPointerAsync(degrees: 12);
            await TurnSecondPointerAsync(degrees: 9);

            // then
            VerifyRotation(bearingDelta: -7);
            VerifyRotation(bearingDelta: 3);
            VerifyRotationCount(2);
        }

        [Fact]
        public async Task ShouldTurnMapTheShortWayWhenPointersCrossHalfTurnAsync()
        {
            // given
            this.mapGestures.Press(FirstPointerId, new ScreenPoint(100, 100));
            this.mapGestures.Press(SecondPointerId, new ScreenPoint(200, 100));
            await TurnSecondPointerAsync(degrees: 175);
            this.canvasMapRendererMock.Invocations.Clear();

            // when
            await TurnSecondPointerAsync(degrees: 185);

            // then
            VerifyRotation(bearingDelta: -10);
            VerifyRotationCount(1);
        }

        [Fact]
        public async Task ShouldTurnMapAroundPressedPointWhenTurningPointerMovesAsync()
        {
            // given
            this.mapGestures.PressToTurn(FirstPointerId, new ScreenPoint(100, 100));

            // when
            await MoveAsync(FirstPointerId, x: 110, y: 130);
            await MoveAsync(FirstPointerId, x: 105, y: 130);
            await ReleaseAsync(FirstPointerId, x: 105, y: 130);
            await MoveAsync(FirstPointerId, x: 200, y: 130);

            // then
            this.canvasMapRendererMock.Verify(renderer =>
                renderer.RotateAsync(new ScreenPoint(100, 100), 8, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.canvasMapRendererMock.Verify(renderer =>
                renderer.RotateAsync(new ScreenPoint(100, 100), -4, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.canvasMapRendererMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldStopTurningMapWhenTurningPointerIsCancelledAsync()
        {
            // given
            this.mapGestures.PressToTurn(FirstPointerId, new ScreenPoint(100, 100));

            // when
            this.mapGestures.Cancel(FirstPointerId);
            await MoveAsync(FirstPointerId, x: 110, y: 100);

            // then
            this.canvasMapRendererMock.VerifyNoOtherCalls();
        }

        private ValueTask TurnSecondPointerAsync(double degrees)
        {
            (double sine, double cosine) = Math.SinCos(double.DegreesToRadians(degrees));

            return MoveAsync(SecondPointerId, x: 100 + 100 * cosine, y: 100 + 100 * sine);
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

        private void VerifyRotation(double bearingDelta)
        {
            this.canvasMapRendererMock.Verify(renderer =>
                renderer.RotateAsync(
                    It.IsAny<ScreenPoint>(),
                    It.Is<double>(actualDelta => Math.Abs(actualDelta - bearingDelta) < 0.000001),
                    It.IsAny<CancellationToken>()),
                        Times.Once);
        }

        private void VerifyRotationCount(int expectedCount)
        {
            this.canvasMapRendererMock.Verify(renderer =>
                renderer.RotateAsync(It.IsAny<ScreenPoint>(), It.IsAny<double>(), It.IsAny<CancellationToken>()),
                    Times.Exactly(expectedCount));
        }

        private void VerifyTap(double x, double y)
        {
            this.canvasMapRendererMock.Verify(renderer =>
                renderer.TapAsync(new ScreenPoint(x, y), It.IsAny<CancellationToken>()),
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
