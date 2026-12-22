// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Avalonia;
using Avalonia.Input;
using TerraMap.Rendering.Raster;
using TerraMap.Rendering.Raster.Models.Renderers;
using TerraMap.Rendering.Skia;
using TerraMap.Rendering.Skia.Models.Renderers;

namespace TerraMap.Avalonia.Views.Bases
{
    public partial class MapBase
    {
        private const double TapDistance = 4;
        private const double ZoomPerWheelStep = 0.5;
        private Point pressedPosition;
        private Point lastPosition;
        private bool isPressed;
        private bool isDragging;

        /// <inheritdoc />
        protected override void OnPointerPressed(PointerPressedEventArgs eventArgs)
        {
            base.OnPointerPressed(eventArgs);

            if (eventArgs.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            {
                this.pressedPosition = eventArgs.GetPosition(this);
                this.lastPosition = this.pressedPosition;
                this.isPressed = true;
                this.isDragging = false;
                eventArgs.Pointer.Capture(this);
                eventArgs.Handled = true;
            }
        }

        /// <inheritdoc />
        protected override async void OnPointerMoved(PointerEventArgs eventArgs)
        {
            base.OnPointerMoved(eventArgs);
            Point position = eventArgs.GetPosition(this);

            this.isDragging |= this.isPressed
                && Point.Distance(position, this.pressedPosition) > TapDistance;

            if (this.isDragging is false || this.initializedRenderer is not ICanvasMapRenderer canvasMapRenderer)
            {
                return;
            }

            Point delta = position - this.lastPosition;
            this.lastPosition = position;
            eventArgs.Handled = true;
            await ReportFailureAsync(() => canvasMapRenderer.PanAsync(delta.X, delta.Y));
        }

        /// <inheritdoc />
        protected override async void OnPointerReleased(PointerReleasedEventArgs eventArgs)
        {
            base.OnPointerReleased(eventArgs);
            bool isTap = this.isPressed && this.isDragging is false;
            StopDragging();

            if (isTap && this.initializedRenderer is ICanvasMapRenderer canvasMapRenderer)
            {
                ScreenPoint screenPoint = GetScreenPoint(eventArgs);
                eventArgs.Handled = true;
                await ReportFailureAsync(() => canvasMapRenderer.TapAsync(screenPoint));
            }
        }

        /// <inheritdoc />
        protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs eventArgs)
        {
            base.OnPointerCaptureLost(eventArgs);
            StopDragging();
        }

        /// <inheritdoc />
        protected override async void OnPointerWheelChanged(PointerWheelEventArgs eventArgs)
        {
            base.OnPointerWheelChanged(eventArgs);

            if (this.initializedRenderer is ICanvasMapRenderer canvasMapRenderer)
            {
                ScreenPoint screenPoint = GetScreenPoint(eventArgs);
                double zoomDelta = eventArgs.Delta.Y * ZoomPerWheelStep;
                eventArgs.Handled = true;
                await ReportFailureAsync(() => canvasMapRenderer.ZoomAsync(screenPoint, zoomDelta));
            }
        }

        private void StopDragging()
        {
            this.isPressed = false;
            this.isDragging = false;
        }

        private ScreenPoint GetScreenPoint(PointerEventArgs eventArgs)
        {
            Point position = eventArgs.GetPosition(this);

            return new ScreenPoint(position.X, position.Y);
        }
    }
}
