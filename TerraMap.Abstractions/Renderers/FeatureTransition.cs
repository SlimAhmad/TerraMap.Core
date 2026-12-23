// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.Layers;

namespace TerraMap.Abstractions.Renderers
{
    /// <summary>
    /// Represents how features move to their new positions.
    /// </summary>
    public class FeatureTransition
    {
        /// <summary>
        /// Gets or sets how long the movement takes. Zero moves the features at once.
        /// </summary>
        public TimeSpan Duration { get; set; }

        /// <summary>
        /// Gets or sets the name in <see cref="MapFeature.Properties"/> that holds a rotation in
        /// degrees, or null. The rotation turns the short way round during the movement.
        /// </summary>
        public string RotationPropertyName { get; set; }
    }
}
