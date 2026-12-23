// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Annotations;

namespace TerraMap.Markers.Clients.Markers
{
    /// <summary>
    /// Shows markers on one map, and moves them smoothly.
    /// </summary>
    public interface IMarkerClient : IAsyncDisposable
    {
        /// <summary>
        /// Adds the markers that are new, and moves the others smoothly from where they are now to their
        /// new position. Markers that aren't in the list stay as they are.
        /// </summary>
        ValueTask AddOrModifyMarkersAsync(
            List<MarkerAnnotation> markers,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Removes a marker. Nothing happens if the map doesn't have it.
        /// </summary>
        ValueTask RemoveMarkerByIdAsync(string markerId, CancellationToken cancellationToken = default);
    }
}
