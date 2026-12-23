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
    /// the map, two pointers also zoom and turn it. Two quick taps on one place zoom in, so a tap
    /// reaches the renderer a moment later. Use one instance for each control, on its UI thread.
    /// </summary>
    public sealed class MapGestures
    {
        private const double TapDistance = 4;
        private const double DoubleTapDistance = 40;
        private const double ZoomPerDoubleTap = 1;
        private const double ZoomPerWheelStep = 0.5;
        private const double MinimumTurn = 10;
        private const double DegreesPerPixel = 0.8;
        private static readonly TimeSpan doubleTapTime = TimeSpan.FromMilliseconds(300);

        private readonly Dictionary<long, ScreenPoint> pointers =
            new Dictionary<long, ScreenPoint>();

        private ScreenPoint pressedPoint;
        private bool isTapPossible;
        private MapTap waitingTap;
        private bool isDoubleTapPossible;
        private double turnedDegrees;
        private bool isTurning;
        private long? turningPointerId;
        private ScreenPoint turningPoint;
        private double turningPosition;

        /// <summary>
        /// Starts to follow a pointer that went down on the map.
        /// </summary>
        /// <param name="pointerId">The id of the finger, pen or mouse.</param>
        /// <param name="screenPoint">Its position on the map, in device-independent pixels.</param>
        public void Press(long pointerId, ScreenPoint screenPoint)
        {
            this.isTapPossible = this.pointers.Count == 0;

            this.isDoubleTapPossible = this.isTapPossible
                && this.waitingTap is not null
                && GetDistance(this.waitingTap.ScreenPoint, screenPoint) <= DoubleTapDistance;

            if (this.isDoubleTapPossible)
            {
                this.waitingTap.IsTakenBack = true;
                this.waitingTap = null;
            }

            this.pointers[pointerId] = screenPoint;
            this.pressedPoint = screenPoint;
            StopTurning(pointerId);
        }

        /// <summary>
        /// Starts to follow a pointer that turns the map when it moves left or right, such as a mouse
        /// with its right button down.
        /// </summary>
        /// <param name="pointerId">The id of the pen or mouse.</param>
        /// <param name="screenPoint">Its position on the map, which stays in place.</param>
        public void PressToTurn(long pointerId, ScreenPoint screenPoint)
        {
            this.turningPointerId = pointerId;
            this.turningPoint = screenPoint;
            this.turningPosition = screenPoint.X;
        }

        /// <summary>
        /// Moves, zooms or turns the map when a pointer moved. Pointers that aren't down do nothing.
        /// </summary>
        /// <param name="canvasMapRenderer">The renderer of the map.</param>
        /// <param name="pointerId">The id of the finger, pen or mouse.</param>
        /// <param name="screenPoint">Its new position on the map.</param>
        public async ValueTask MoveAsync(
            ICanvasMapRenderer canvasMapRenderer,
            long pointerId,
            ScreenPoint screenPoint)
        {
            if (this.turningPointerId == pointerId)
            {
                double distanceX = screenPoint.X - this.turningPosition;
                this.turningPosition = screenPoint.X;
                await canvasMapRenderer.RotateAsync(this.turningPoint, bearingDelta: distanceX * DegreesPerPixel);

                return;
            }

            this.isTapPossible &= GetDistance(this.pressedPoint, screenPoint) <= TapDistance;

            if (this.isTapPossible || this.pointers.ContainsKey(pointerId) is false)
            {
                return;
            }

            (ScreenPoint previousCenter, double previousDistance, double previousDegrees) = GetSpan();
            this.pointers[pointerId] = screenPoint;
            (ScreenPoint center, double distance, double degrees) = GetSpan();

            await canvasMapRenderer.PanAsync(
                deltaX: center.X - previousCenter.X,
                deltaY: center.Y - previousCenter.Y);

            if (previousDistance > 0 && distance > 0)
            {
                await canvasMapRenderer.ZoomAsync(center, zoomDelta: Math.Log2(distance / previousDistance));

                // The short way around, between -180 and 180 degrees.
                double turn = Math.IEEERemainder(degrees - previousDegrees, 360);
                this.turnedDegrees += turn;
                this.isTurning |= Math.Abs(this.turnedDegrees) >= MinimumTurn;

                if (this.isTurning && turn != 0)
                {
                    await canvasMapRenderer.RotateAsync(center, bearingDelta: -turn);
                }
            }
        }

        /// <summary>
        /// Stops following a pointer that went up. If it barely moved, taps the map, or zooms in at
        /// the second of two quick taps.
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
            StopTurning(pointerId);

            if (isTap && this.isDoubleTapPossible)
            {
                await canvasMapRenderer.ZoomAsync(screenPoint, ZoomPerDoubleTap);
            }
            else if (isTap)
            {
                await TapUnlessTappedAgainAsync(canvasMapRenderer, screenPoint);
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
            StopTurning(pointerId);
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

        private async ValueTask TapUnlessTappedAgainAsync(
            ICanvasMapRenderer canvasMapRenderer,
            ScreenPoint screenPoint)
        {
            var mapTap = new MapTap(screenPoint);
            this.waitingTap = mapTap;
            await Task.Delay(doubleTapTime);

            if (mapTap.IsTakenBack is false)
            {
                // A tap somewhere else can be waiting by now.
                this.waitingTap = this.waitingTap == mapTap ? null : this.waitingTap;
                await canvasMapRenderer.TapAsync(screenPoint);
            }
        }

        private void StopTurning(long pointerId)
        {
            this.isTurning = false;
            this.turnedDegrees = 0;

            if (this.turningPointerId == pointerId)
            {
                this.turningPointerId = null;
            }
        }

        private (ScreenPoint Center, double Distance, double Degrees) GetSpan()
        {
            ScreenPoint firstPoint = this.pointers.Values.First();
            ScreenPoint lastPoint = this.pointers.Values.Last();

            var center = new ScreenPoint(
                (firstPoint.X + lastPoint.X) / 2,
                (firstPoint.Y + lastPoint.Y) / 2);

            double radians = Math.Atan2(lastPoint.Y - firstPoint.Y, lastPoint.X - firstPoint.X);

            return (center, GetDistance(firstPoint, lastPoint), double.RadiansToDegrees(radians));
        }

        private static double GetDistance(ScreenPoint firstPoint, ScreenPoint secondPoint) =>
            Math.Sqrt(Math.Pow(firstPoint.X - secondPoint.X, 2) + Math.Pow(firstPoint.Y - secondPoint.Y, 2));

        private sealed class MapTap
        {
            public MapTap(ScreenPoint screenPoint) =>
                ScreenPoint = screenPoint;

            public ScreenPoint ScreenPoint { get; }
            public bool IsTakenBack { get; set; }
        }
    }
}
