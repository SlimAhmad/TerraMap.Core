// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using SkiaSharp.Views.Maui;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.Skia;

namespace TerraMap.Maui.Views.Bases
{
    public partial class MapBase
    {
        private const double WheelDeltaPerStep = 120;
        private readonly MapGestures mapGestures = new MapGestures();

        /// <inheritdoc />
        protected override async void OnTouch(SKTouchEventArgs eventArgs)
        {
            base.OnTouch(eventArgs);

            if (this.initializedRenderer is ICanvasMapRenderer canvasMapRenderer)
            {
                eventArgs.Handled = true;
                await ReportFailureAsync(() => FollowPointerAsync(canvasMapRenderer, eventArgs));
            }
        }

        private async ValueTask FollowPointerAsync(
            ICanvasMapRenderer canvasMapRenderer,
            SKTouchEventArgs eventArgs)
        {
            var screenPoint = new ScreenPoint(
                eventArgs.Location.X / this.mapViewport.PixelRatio,
                eventArgs.Location.Y / this.mapViewport.PixelRatio);

            switch (eventArgs.ActionType)
            {
                case SKTouchAction.Pressed when eventArgs.MouseButton is SKMouseButton.Left:
                    this.mapGestures.Press(eventArgs.Id, screenPoint);
                    break;

                case SKTouchAction.Pressed when eventArgs.MouseButton is SKMouseButton.Right:
                    this.mapGestures.PressToTurn(eventArgs.Id, screenPoint);
                    break;

                case SKTouchAction.Moved:
                    await this.mapGestures.MoveAsync(canvasMapRenderer, eventArgs.Id, screenPoint);
                    break;

                case SKTouchAction.Released:
                    await this.mapGestures.ReleaseAsync(canvasMapRenderer, eventArgs.Id, screenPoint);
                    break;

                case SKTouchAction.Cancelled:
                    this.mapGestures.Cancel(eventArgs.Id);
                    break;

                case SKTouchAction.WheelChanged:
                    await this.mapGestures.TurnWheelAsync(
                        canvasMapRenderer,
                        screenPoint,
                        stepCount: eventArgs.WheelDelta / WheelDeltaPerStep);

                    break;
            }
        }
    }
}
