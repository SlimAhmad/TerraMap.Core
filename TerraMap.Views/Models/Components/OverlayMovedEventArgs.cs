// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.Geometries;

namespace TerraMap.Views.Models.Components
{
    /// <summary>
    /// Says where the user moved a control that is on a map, such as a pin.
    /// </summary>
    public class OverlayMovedEventArgs : EventArgs
    {
        public OverlayMovedEventArgs(Coordinate coordinate, bool isFinished)
        {
            Coordinate = coordinate;
            IsFinished = isFinished;
        }

        /// <summary>
        /// Gets the new place on the earth.
        /// </summary>
        public Coordinate Coordinate { get; }

        /// <summary>
        /// Gets whether the movement has ended.
        /// </summary>
        public bool IsFinished { get; }
    }
}
