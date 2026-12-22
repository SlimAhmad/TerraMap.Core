// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;

namespace TerraMap.Abstractions.Layers
{
    /// <summary>
    /// Represents data that one or more layers draw.
    /// </summary>
    public class MapSource
    {
        /// <summary>
        /// Gets or sets the id, unique within the map.
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets where the data comes from.
        /// </summary>
        public MapSourceType Type { get; set; }

        /// <summary>
        /// Gets or sets the features, for a source of type <see cref="MapSourceType.Features"/>.
        /// </summary>
        public List<MapFeature> Features { get; set; }

        /// <summary>
        /// Gets or sets how points are grouped, or null for no grouping.
        /// </summary>
        public ClusterOptions Clustering { get; set; }

        /// <summary>
        /// Gets or sets the credit that must be visible, or null if none is required.
        /// </summary>
        public string Attribution { get; set; }
    }
}
