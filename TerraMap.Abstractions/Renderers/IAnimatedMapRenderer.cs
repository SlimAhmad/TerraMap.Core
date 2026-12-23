// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Layers;

namespace TerraMap.Abstractions.Renderers
{
    /// <summary>
    /// Defines a renderer that moves features smoothly by itself, so that the app sends every
    /// position once and not every step of the movement.
    /// </summary>
    public interface IAnimatedMapRenderer : IMapRenderer
    {
        /// <summary>
        /// Adds features to a source, or moves the ones that it already has. The other features of
        /// the source stay as they are.
        /// </summary>
        ValueTask MoveFeaturesAsync(
            string mapSourceId,
            List<MapFeature> mapFeatures,
            FeatureTransition featureTransition,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Removes features from a source. Ids that the source doesn't have are ignored.
        /// </summary>
        ValueTask RemoveFeaturesByIdsAsync(
            string mapSourceId,
            List<string> mapFeatureIds,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Hides the first part of a line, for example the part of a route that a vehicle has driven.
        /// The start of the line moves smoothly from where it is now. A fraction of 0 shows the whole
        /// line, and 1 hides it.
        /// </summary>
        ValueTask TrimLineAsync(
            string mapSourceId,
            string mapFeatureId,
            double fraction,
            TimeSpan duration,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Keeps a feature in the middle of the map while it moves, until the user moves the map or
        /// <see cref="StopFollowingAsync"/> is called. The feature may be added later.
        /// </summary>
        ValueTask FollowFeatureAsync(
            string mapSourceId,
            string mapFeatureId,
            FeatureCamera featureCamera,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Leaves the camera where it is, whatever the feature that it followed does next.
        /// </summary>
        ValueTask StopFollowingAsync(CancellationToken cancellationToken = default);
    }
}
