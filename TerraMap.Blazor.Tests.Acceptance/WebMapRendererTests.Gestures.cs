// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Playwright;

namespace TerraMap.Blazor.Tests.Acceptance
{
    public abstract partial class WebMapRendererTests
    {
        [Fact]
        public async Task ShouldRaiseMapGesturedOnlyIfUserMovesMapAsync()
        {
            // given
            int gestureCount = 0;
            this.webMapRenderer.MapGestured += (_, _) => Interlocked.Increment(ref gestureCount);

            // when
            await SetCameraAsync(longitude: 10);
            await TapAsync(center);
            await Task.Delay(millisecondsDelay: 500, TestContext.Current.CancellationToken);
            int countWithoutGesture = gestureCount;
            await DragMapAsync(moveX: 60);
            await WaitUntilAsync(() => gestureCount > countWithoutGesture);

            // The map glides on for a moment, which is still the same movement.
            await Task.Delay(millisecondsDelay: 1500, TestContext.Current.CancellationToken);
            int countAfterDrag = gestureCount;
            await this.page.Mouse.WheelAsync(deltaX: 0, deltaY: -200);
            await WaitUntilAsync(() => gestureCount > countAfterDrag);

            // then
            countWithoutGesture.Should().Be(0);
        }

        [Fact]
        public async Task ShouldNotRaiseMapGesturedIfWindowChangesSizeAsync()
        {
            // given
            int gestureCount = 0;
            this.webMapRenderer.MapGestured += (_, _) => Interlocked.Increment(ref gestureCount);

            // when
            await this.page.SetViewportSizeAsync(width: 300, height: Height);
            await Task.Delay(millisecondsDelay: 500, TestContext.Current.CancellationToken);
            int countAfterChangeOfSize = gestureCount;
            await DragMapAsync(moveX: 60);
            await WaitUntilAsync(() => gestureCount > countAfterChangeOfSize);

            // then
            countAfterChangeOfSize.Should().Be(0);
        }

        private async ValueTask DragMapAsync(float moveX)
        {
            await this.page.Mouse.MoveAsync((float)center.X, (float)center.Y);
            await this.page.Mouse.DownAsync();

            await this.page.Mouse.MoveAsync(
                (float)center.X + moveX,
                (float)center.Y,
                new MouseMoveOptions { Steps = 5 });

            // The libraries take the movement at their next frame.
            await Task.Delay(millisecondsDelay: 200, TestContext.Current.CancellationToken);
            await this.page.Mouse.UpAsync();
        }
    }
}
