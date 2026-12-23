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

        /// <param name="dispatchAction">Runs an action on the UI thread of the control.</param>
        public OverlayTracker(Action<Action> dispatchAction)
        {
        }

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
            throw new NotImplementedException();
        }

        /// <summary>
        /// Follows another place or feature. Pass null for none.
        /// </summary>
        public void UseAnchor(MapAnchor newMapAnchor)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Starts to follow a pointer that went down on the control.
        /// </summary>
        /// <param name="screenPoint">The position of the pointer on the map.</param>
        public void Press(ScreenPoint screenPoint)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Moves the control with the pointer that went down on it.
        /// </summary>
        /// <param name="screenPoint">The position of the pointer on the map.</param>
        public async ValueTask MoveAsync(ScreenPoint screenPoint)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Leaves the control where the pointer went up.
        /// </summary>
        public async ValueTask ReleaseAsync()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Forgets the pointer, and shows the control at its place on the map again.
        /// </summary>
        public void Cancel()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Moves the control by a distance in device-independent pixels, as when the user presses a key.
        /// </summary>
        public async ValueTask MoveByAsync(double deltaX, double deltaY)
        {
            throw new NotImplementedException();
        }
    }
}
