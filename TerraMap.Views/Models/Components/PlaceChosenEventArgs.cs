// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.Geometries;

namespace TerraMap.Views.Models.Components
{
    /// <summary>
    /// Provides the place that the user chose with a pin.
    /// </summary>
    public class PlaceChosenEventArgs : EventArgs
    {
        public PlaceChosenEventArgs(Coordinate coordinate) =>
            Coordinate = coordinate;

        /// <summary>
        /// Gets the position of the pin.
        /// </summary>
        public Coordinate Coordinate { get; }
    }
}
