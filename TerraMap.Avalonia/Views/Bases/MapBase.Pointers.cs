// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Avalonia;
using Avalonia.Input;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.Skia;

namespace TerraMap.Avalonia.Views.Bases
{
    public partial class MapBase
    {
        private readonly MapGestures mapGestures = new MapGestures();

        /// <inheritdoc />
        protected override void OnPointerPressed(PointerPressedEventArgs eventArgs)
        {
            base.OnPointerPressed(eventArgs);

            PointerPointProperties properties = eventArgs.GetCurrentPoint(this).Properties;

            if (properties.IsLeftButtonPressed)
            {
                this.mapGestures.Press(eventArgs.Pointer.Id, GetScreenPoint(eventArgs));
                eventArgs.Pointer.Capture(this);
                eventArgs.Handled = true;
            }
            else if (properties.IsRightButtonPressed)
            {
                this.mapGestures.PressToTurn(eventArgs.Pointer.Id, GetScreenPoint(eventArgs));
                eventArgs.Pointer.Capture(this);
                eventArgs.Handled = true;
            }
        }

        /// <inheritdoc />
        protected override async void OnPointerMoved(PointerEventArgs eventArgs)
        {
            base.OnPointerMoved(eventArgs);

            if (this.initializedRenderer is ICanvasMapRenderer canvasMapRenderer
                && eventArgs.Pointer.Captured == this)
            {
                ScreenPoint screenPoint = GetScreenPoint(eventArgs);
                eventArgs.Handled = true;

                await ReportFailureAsync(() =>
                    this.mapGestures.MoveAsync(canvasMapRenderer, eventArgs.Pointer.Id, screenPoint));
            }
        }

        /// <inheritdoc />
        protected override async void OnPointerReleased(PointerReleasedEventArgs eventArgs)
        {
            base.OnPointerReleased(eventArgs);

            if (this.initializedRenderer is ICanvasMapRenderer canvasMapRenderer)
            {
                ScreenPoint screenPoint = GetScreenPoint(eventArgs);
                eventArgs.Handled = true;

                await ReportFailureAsync(() =>
                    this.mapGestures.ReleaseAsync(canvasMapRenderer, eventArgs.Pointer.Id, screenPoint));
            }
        }

        /// <inheritdoc />
        protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs eventArgs)
        {
            base.OnPointerCaptureLost(eventArgs);
            this.mapGestures.Cancel(eventArgs.Pointer.Id);
        }

        /// <inheritdoc />
        protected override async void OnPointerWheelChanged(PointerWheelEventArgs eventArgs)
        {
            base.OnPointerWheelChanged(eventArgs);

            if (this.initializedRenderer is ICanvasMapRenderer canvasMapRenderer)
            {
                ScreenPoint screenPoint = GetScreenPoint(eventArgs);
                eventArgs.Handled = true;

                await ReportFailureAsync(() =>
                    this.mapGestures.TurnWheelAsync(canvasMapRenderer, screenPoint, eventArgs.Delta.Y));
            }
        }

        private ScreenPoint GetScreenPoint(PointerEventArgs eventArgs)
        {
            Point position = eventArgs.GetPosition(this);

            return new ScreenPoint(position.X, position.Y);
        }
    }
}
