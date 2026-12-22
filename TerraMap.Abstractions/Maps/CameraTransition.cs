// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;

namespace TerraMap.Abstractions.Maps
{
    /// <summary>
    /// Represents how the camera moves to a new position.
    /// </summary>
    public class CameraTransition
    {
        /// <summary>
        /// Gets or sets the kind of movement.
        /// </summary>
        public CameraTransitionType Type { get; set; }

        /// <summary>
        /// Gets or sets how long the movement takes.
        /// </summary>
        public TimeSpan Duration { get; set; }
    }
}
