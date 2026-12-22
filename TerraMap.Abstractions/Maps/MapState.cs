// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Abstractions.Maps
{
    /// <summary>
    /// Represents everything that decides which part of the world is visible.
    /// </summary>
    public class MapState
    {
        /// <summary>
        /// Gets or sets where the map is looking.
        /// </summary>
        public MapCamera Camera { get; set; }

        /// <summary>
        /// Gets or sets the space to keep clear on each side.
        /// </summary>
        public MapPadding Padding { get; set; }

        /// <summary>
        /// Gets or sets the size of the map on the screen.
        /// </summary>
        public MapViewport Viewport { get; set; }

        /// <summary>
        /// Gets or sets the limits of the camera.
        /// </summary>
        public CameraConstraints Constraints { get; set; }
    }
}
