// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Abstractions.Maps
{
    /// <summary>
    /// Defines how the camera moves to a new position.
    /// </summary>
    public enum CameraTransitionType
    {
        /// <summary>
        /// Moves at once.
        /// </summary>
        Jump,

        /// <summary>
        /// Starts fast and slows down until it stops.
        /// </summary>
        Ease,

        /// <summary>
        /// Zooms out, travels and zooms in again.
        /// </summary>
        Fly,

        /// <summary>
        /// Moves at an even speed. Use it to follow a vehicle, because <see cref="Ease"/> stops at
        /// every new position.
        /// </summary>
        Linear
    }
}
