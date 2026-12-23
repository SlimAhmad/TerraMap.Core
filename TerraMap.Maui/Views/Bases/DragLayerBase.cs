// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Microsoft.Maui.Graphics;
using SkiaSharp.Views.Maui;
using SkiaSharp.Views.Maui.Controls;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Maui.Views.Bases
{
    /// <summary>
    /// An invisible layer that follows one pointer. The gestures of .NET MAUI report a movement
    /// relative to the control, which jumps when the control moves with the pointer.
    /// </summary>
    public class DragLayerBase : SKCanvasView
    {
        private long? pointerId;

        public DragLayerBase() =>
            EnableTouchEvents = true;

        /// <summary>
        /// Occurs when a pointer goes down on the layer. The position is relative to the layer.
        /// </summary>
        public event EventHandler<ScreenPoint> Pressed;

        /// <summary>
        /// Occurs when the pointer moves. The position is relative to the layer.
        /// </summary>
        public event EventHandler<ScreenPoint> Dragged;

        /// <summary>
        /// Occurs when the pointer goes up.
        /// </summary>
        public event EventHandler Released;

        /// <summary>
        /// Occurs when the platform takes the pointer away.
        /// </summary>
        public event EventHandler Cancelled;

        /// <summary>
        /// Asks for no space, because the layer covers the control that it is in. The canvas would
        /// ask for all the space that there is on Android, and make the control as tall as the map.
        /// </summary>
        protected override Size MeasureOverride(double widthConstraint, double heightConstraint) =>
            DesiredSize = Size.Zero;

        /// <inheritdoc />
        protected override void OnTouch(SKTouchEventArgs eventArgs)
        {
            base.OnTouch(eventArgs);
            FollowTouch(eventArgs);
        }

        internal void FollowTouch(SKTouchEventArgs eventArgs)
        {
            eventArgs.Handled = true;

            if (eventArgs.ActionType is SKTouchAction.Pressed && this.pointerId is null)
            {
                this.pointerId = eventArgs.Id;
                Pressed?.Invoke(this, GetPosition(eventArgs));
            }
            else if (eventArgs.Id == this.pointerId)
            {
                FollowPointer(eventArgs);
            }
        }

        private void FollowPointer(SKTouchEventArgs eventArgs)
        {
            switch (eventArgs.ActionType)
            {
                case SKTouchAction.Moved:
                    Dragged?.Invoke(this, GetPosition(eventArgs));
                    break;

                case SKTouchAction.Released:
                    this.pointerId = null;
                    Released?.Invoke(this, EventArgs.Empty);
                    break;

                case SKTouchAction.Cancelled:
                    this.pointerId = null;
                    Cancelled?.Invoke(this, EventArgs.Empty);
                    break;
            }
        }

        private ScreenPoint GetPosition(SKTouchEventArgs eventArgs)
        {
            double pixelRatio = CanvasSize.Width > 0 && Width > 0 ? CanvasSize.Width / Width : 1;

            return new ScreenPoint(eventArgs.Location.X / pixelRatio, eventArgs.Location.Y / pixelRatio);
        }
    }
}
