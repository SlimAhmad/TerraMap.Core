// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using TerraMap.Abstractions.Geometries;

namespace TerraMap.Abstractions.Layers
{
    /// <summary>
    /// Represents one thing on the map. The id stays the same when the feature changes.
    /// </summary>
    public class MapFeature
    {
        /// <summary>
        /// Gets or sets the id, unique within its source.
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the shape.
        /// </summary>
        public IGeometry Geometry { get; set; }

        /// <summary>
        /// Gets or sets the data that styles and taps can use.
        /// </summary>
        public Dictionary<string, object> Properties { get; set; }
    }
}
