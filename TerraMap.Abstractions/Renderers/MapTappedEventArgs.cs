// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Abstractions.Renderers
{
    /// <summary>
    /// Provides the place on the map that was tapped.
    /// </summary>
    public class MapTappedEventArgs : EventArgs
    {
        public MapTappedEventArgs(ScreenPoint screenPoint, Coordinate coordinate)
        {
            ScreenPoint = screenPoint;
            Coordinate = coordinate;
        }

        /// <summary>
        /// Gets the point in the map view that was tapped, in device-independent pixels.
        /// </summary>
        public ScreenPoint ScreenPoint { get; }

        /// <summary>
        /// Gets the position on the earth that was tapped.
        /// </summary>
        public Coordinate Coordinate { get; }
    }
}
