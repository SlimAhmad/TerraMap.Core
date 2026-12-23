// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.Geometries;

namespace TerraMap.Blazor.Models.Renderers
{
    /// <summary>
    /// Provides where the user moved an overlay.
    /// </summary>
    public class WebMapOverlayMovedEventArgs : EventArgs
    {
        public WebMapOverlayMovedEventArgs(string overlayId, Coordinate coordinate, bool isFinished)
        {
            OverlayId = overlayId;
            Coordinate = coordinate;
            IsFinished = isFinished;
        }

        /// <summary>
        /// Gets the id of the overlay.
        /// </summary>
        public string OverlayId { get; }

        /// <summary>
        /// Gets the new position of the overlay.
        /// </summary>
        public Coordinate Coordinate { get; }

        /// <summary>
        /// Gets whether the user let go of the overlay. It's false while the user still drags it.
        /// </summary>
        public bool IsFinished { get; }
    }
}
