// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Abstractions.Renderers
{
    /// <summary>
    /// Provides the new camera after the map moved.
    /// </summary>
    public class MapCameraChangedEventArgs : EventArgs
    {
        public MapCameraChangedEventArgs(MapCamera camera) =>
            Camera = camera;

        /// <summary>
        /// Gets the new camera.
        /// </summary>
        public MapCamera Camera { get; }
    }
}
