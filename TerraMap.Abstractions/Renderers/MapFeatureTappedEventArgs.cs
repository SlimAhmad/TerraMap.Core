// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.Geometries;

namespace TerraMap.Abstractions.Renderers
{
    /// <summary>
    /// Provides the feature that was tapped.
    /// </summary>
    public class MapFeatureTappedEventArgs : EventArgs
    {
        public MapFeatureTappedEventArgs(string layerId, string featureId, Coordinate coordinate)
        {
            LayerId = layerId;
            FeatureId = featureId;
            Coordinate = coordinate;
        }

        /// <summary>
        /// Gets the id of the layer that drew the feature.
        /// </summary>
        public string LayerId { get; }

        /// <summary>
        /// Gets the id of the feature.
        /// </summary>
        public string FeatureId { get; }

        /// <summary>
        /// Gets the position that was tapped.
        /// </summary>
        public Coordinate Coordinate { get; }
    }
}
