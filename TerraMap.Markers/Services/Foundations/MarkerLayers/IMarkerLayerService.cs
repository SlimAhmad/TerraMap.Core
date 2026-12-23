// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Annotations;

namespace TerraMap.Markers.Services.Foundations.MarkerLayers
{
    internal interface IMarkerLayerService
    {
        /// <summary>
        /// Returns whether the map moves markers by itself.
        /// </summary>
        ValueTask<bool> RetrieveIsAnimatedAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Shows these markers in place of all the others.
        /// </summary>
        ValueTask ModifyAllMarkersAsync(
            List<MarkerAnnotation> markers,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Lets the map move these markers and keep the others.
        /// </summary>
        ValueTask ModifyMarkersAsync(
            List<MarkerAnnotation> markers,
            TimeSpan movementDuration,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Lets the map remove one marker and keep the others.
        /// </summary>
        ValueTask RemoveMarkerByIdAsync(string markerId, CancellationToken cancellationToken = default);
    }
}
