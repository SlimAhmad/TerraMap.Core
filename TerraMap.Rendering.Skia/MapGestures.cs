// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Rendering.Skia
{
    /// <summary>
    /// Turns what a mouse, a pen or fingers do into calls of a renderer. One pointer drags or taps
    /// the map, two pointers also zoom it. Use one instance for each control, on its UI thread.
    /// </summary>
    public sealed class MapGestures
    {
        private const double TapDistance = 4;
        private const double ZoomPerWheelStep = 0.5;

        private readonly Dictionary<long, ScreenPoint> pointers =
            new Dictionary<long, ScreenPoint>();

        private ScreenPoint pressedPoint;
        private bool isTapPossible;

        /// <summary>
        /// Starts to follow a pointer that went down on the map.
        /// </summary>
        /// <param name="pointerId">The id of the finger, pen or mouse.</param>
        /// <param name="screenPoint">Its position on the map, in device-independent pixels.</param>
        public void Press(long pointerId, ScreenPoint screenPoint)
        {
            this.isTapPossible = this.pointers.Count == 0;
            this.pointers[pointerId] = screenPoint;
            this.pressedPoint = screenPoint;
        }

        /// <summary>
        /// Starts to follow a pointer that turns the map when it moves left or right, such as a mouse
        /// with its right button down.
        /// </summary>
        /// <param name="pointerId">The id of the pen or mouse.</param>
        /// <param name="screenPoint">Its position on the map, which stays in place.</param>
        public void PressToTurn(long pointerId, ScreenPoint screenPoint)
        {
        }

        /// <summary>
        /// Moves or zooms the map when a pointer moved. Pointers that aren't down do nothing.
        /// </summary>
        /// <param name="canvasMapRenderer">The renderer of the map.</param>
        /// <param name="pointerId">The id of the finger, pen or mouse.</param>
        /// <param name="screenPoint">Its new position on the map.</param>
        public async ValueTask MoveAsync(
            ICanvasMapRenderer canvasMapRenderer,
            long pointerId,
            ScreenPoint screenPoint)
        {
            this.isTapPossible &= GetDistance(this.pressedPoint, screenPoint) <= TapDistance;

            if (this.isTapPossible || this.pointers.ContainsKey(pointerId) is false)
            {
                return;
            }

            (ScreenPoint previousCenter, double previousDistance) = GetSpan();
            this.pointers[pointerId] = screenPoint;
            (ScreenPoint center, double distance) = GetSpan();

            await canvasMapRenderer.PanAsync(
                deltaX: center.X - previousCenter.X,
                deltaY: center.Y - previousCenter.Y);

            if (previousDistance > 0 && distance > 0)
            {
                await canvasMapRenderer.ZoomAsync(center, zoomDelta: Math.Log2(distance / previousDistance));
            }
        }

        /// <summary>
        /// Stops following a pointer that went up, and taps the map if it barely moved.
        /// </summary>
        /// <param name="canvasMapRenderer">The renderer of the map.</param>
        /// <param name="pointerId">The id of the finger, pen or mouse.</param>
        /// <param name="screenPoint">Its last position on the map.</param>
        public async ValueTask ReleaseAsync(
            ICanvasMapRenderer canvasMapRenderer,
            long pointerId,
            ScreenPoint screenPoint)
        {
            bool isTap = this.pointers.Remove(pointerId) && this.isTapPossible;
            this.isTapPossible = false;

            if (isTap)
            {
                await canvasMapRenderer.TapAsync(screenPoint);
            }
        }

        /// <summary>
        /// Stops following a pointer that the system took away.
        /// </summary>
        /// <param name="pointerId">The id of the finger, pen or mouse.</param>
        public void Cancel(long pointerId)
        {
            this.pointers.Remove(pointerId);
            this.isTapPossible = false;
        }

        /// <summary>
        /// Zooms the map while the position under the pointer stays in place.
        /// </summary>
        /// <param name="canvasMapRenderer">The renderer of the map.</param>
        /// <param name="screenPoint">The position of the pointer on the map.</param>
        /// <param name="stepCount">The number of wheel steps. More than 0 zooms in.</param>
        public async ValueTask TurnWheelAsync(
            ICanvasMapRenderer canvasMapRenderer,
            ScreenPoint screenPoint,
            double stepCount)
        {
            await canvasMapRenderer.ZoomAsync(screenPoint, zoomDelta: stepCount * ZoomPerWheelStep);
        }

        private (ScreenPoint Center, double Distance) GetSpan()
        {
            ScreenPoint firstPoint = this.pointers.Values.First();
            ScreenPoint lastPoint = this.pointers.Values.Last();

            var center = new ScreenPoint(
                (firstPoint.X + lastPoint.X) / 2,
                (firstPoint.Y + lastPoint.Y) / 2);

            return (center, GetDistance(firstPoint, lastPoint));
        }

        private static double GetDistance(ScreenPoint firstPoint, ScreenPoint secondPoint) =>
            Math.Sqrt(Math.Pow(firstPoint.X - secondPoint.X, 2) + Math.Pow(firstPoint.Y - secondPoint.Y, 2));
    }
}
