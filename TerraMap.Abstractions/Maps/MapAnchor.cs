// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Geometries;

namespace TerraMap.Abstractions.Maps
{
    /// <summary>
    /// Says to what part of the map something is attached, such as a popup. Set either
    /// <see cref="Coordinate"/>, or <see cref="SourceId"/> and <see cref="FeatureId"/>.
    /// </summary>
    public class MapAnchor
    {
        /// <summary>
        /// Gets or sets a fixed position, or null to follow a feature.
        /// </summary>
        public Coordinate Coordinate { get; set; }

        /// <summary>
        /// Gets or sets the id of the source that has the feature to follow.
        /// </summary>
        public string SourceId { get; set; }

        /// <summary>
        /// Gets or sets the id of the point feature to follow, such as a vehicle that moves.
        /// </summary>
        public string FeatureId { get; set; }
    }
}
