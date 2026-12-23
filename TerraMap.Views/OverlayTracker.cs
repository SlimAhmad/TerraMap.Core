// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Views.Models.Components;

namespace TerraMap.Views
{
    /// <summary>
    /// Knows at which point of the screen a control must be to stay at its place on the map, and
    /// where on the map the user moves it. Use one instance for each control, on its UI thread.
    /// </summary>
    public sealed class OverlayTracker
    {
        private const double MinimumMoveDistance = 4;

        private readonly Action<Action> dispatchAction;
        private IOverlayMapRenderer mapRenderer;
        private MapAnchor mapAnchor;
        private bool isUpdating;
        private bool isUpdateNeeded;
        private ScreenPoint? pressedPoint;
        private ScreenPoint pressedPlace;
        private bool isMoving;

        /// <param name="dispatchAction">Runs an action on the UI thread of the control.</param>
        public OverlayTracker(Action<Action> dispatchAction) =>
            this.dispatchAction = dispatchAction;

        /// <summary>
        /// Occurs when <see cref="Point"/> has changed.
        /// </summary>
        public event EventHandler PointChanged;

        /// <summary>
        /// Occurs while the user moves the control, and when the movement has ended.
        /// </summary>
        public event EventHandler<OverlayMovedEventArgs> Moved;

        /// <summary>
        /// Gets the point of the map where the control must be, or null if it has no place there.
        /// </summary>
        public ScreenPoint? Point { get; private set; }

        /// <summary>
        /// Follows the map of another renderer. Pass null to stop.
        /// </summary>
        public void UseRenderer(IOverlayMapRenderer overlayMapRenderer)
        {
            if (this.mapRenderer is not null)
            {
                this.mapRenderer.PlacesMoved -= OnPlacesMoved;
            }

            this.mapRenderer = overlayMapRenderer;
            Cancel();

            if (this.mapRenderer is not null)
            {
                this.mapRenderer.PlacesMoved += OnPlacesMoved;
            }

            Update();
        }

        /// <summary>
        /// Follows another place or feature. Pass null for none.
        /// </summary>
        public void UseAnchor(MapAnchor newMapAnchor)
        {
            this.mapAnchor = newMapAnchor;
            Update();
        }

        /// <summary>
        /// Starts to follow a pointer that went down on the control.
        /// </summary>
        /// <param name="screenPoint">The position of the pointer on the map.</param>
        public void Press(ScreenPoint screenPoint)
        {
            if (Point is ScreenPoint place)
            {
                this.pressedPoint = screenPoint;
                this.pressedPlace = place;
            }
        }

        /// <summary>
        /// Moves the control with the pointer that went down on it.
        /// </summary>
        /// <param name="screenPoint">The position of the pointer on the map.</param>
        public async ValueTask MoveAsync(ScreenPoint screenPoint)
        {
            if (this.pressedPoint is not ScreenPoint startPoint)
            {
                return;
            }

            double deltaX = screenPoint.X - startPoint.X;
            double deltaY = screenPoint.Y - startPoint.Y;
            this.isMoving = this.isMoving || double.Hypot(deltaX, deltaY) >= MinimumMoveDistance;

            if (this.isMoving)
            {
                ShowPoint(new ScreenPoint(this.pressedPlace.X + deltaX, this.pressedPlace.Y + deltaY));
                await ReportMoveAsync(isFinished: false);
            }
        }

        /// <summary>
        /// Leaves the control where the pointer went up.
        /// </summary>
        public async ValueTask ReleaseAsync()
        {
            bool wasMoving = this.isMoving;
            this.pressedPoint = null;
            this.isMoving = false;

            if (wasMoving)
            {
                await ReportMoveAsync(isFinished: true);
            }
        }

        /// <summary>
        /// Forgets the pointer, and shows the control at its place on the map again.
        /// </summary>
        public void Cancel()
        {
            this.pressedPoint = null;

            if (this.isMoving)
            {
                this.isMoving = false;
                Update();
            }
        }

        /// <summary>
        /// Moves the control by a distance in device-independent pixels, as when the user presses a key.
        /// </summary>
        public async ValueTask MoveByAsync(double deltaX, double deltaY)
        {
            if (Point is ScreenPoint place)
            {
                ShowPoint(new ScreenPoint(place.X + deltaX, place.Y + deltaY));
                await ReportMoveAsync(isFinished: true);
            }
        }

        private async ValueTask ReportMoveAsync(bool isFinished)
        {
            if (await FindCoordinateAsync() is Coordinate coordinate)
            {
                Moved?.Invoke(this, new OverlayMovedEventArgs(coordinate, isFinished));
            }
            else
            {
                Update();
            }
        }

        private async ValueTask<Coordinate> FindCoordinateAsync()
        {
            try
            {
                return this.mapRenderer is not null && Point is ScreenPoint place
                    ? await this.mapRenderer.RetrieveCoordinateAsync(place)
                    : null;
            }
            catch (Exception)
            {
                // The renderer has logged the failure. The control returns to its place on the map.
                return null;
            }
        }

        private void OnPlacesMoved(object sender, EventArgs eventArgs) =>
            this.dispatchAction(Update);

        // The renderer can report the next movement before it has answered. Then one more answer is enough.
        private async void Update()
        {
            this.isUpdateNeeded = true;

            if (this.isUpdating)
            {
                return;
            }

            this.isUpdating = true;

            while (this.isUpdateNeeded)
            {
                this.isUpdateNeeded = false;
                await UpdatePointAsync();
            }

            this.isUpdating = false;
        }

        private async ValueTask UpdatePointAsync()
        {
            IOverlayMapRenderer usedRenderer = this.mapRenderer;
            MapAnchor usedAnchor = this.mapAnchor;

            try
            {
                ScreenPoint? newPoint = usedRenderer is null || usedAnchor is null
                    ? null
                    : await usedRenderer.RetrieveScreenPointAsync(usedAnchor);

                if (this.isMoving is false && usedRenderer == this.mapRenderer && usedAnchor == this.mapAnchor)
                {
                    ShowPoint(newPoint);
                }
            }
            catch (Exception)
            {
                // The renderer has logged the failure. The control stays at its last point.
            }
        }

        private void ShowPoint(ScreenPoint? newPoint)
        {
            if (Point != newPoint)
            {
                Point = newPoint;
                PointChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }
}
