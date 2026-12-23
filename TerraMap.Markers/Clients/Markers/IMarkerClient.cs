// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Annotations;
using TerraMap.Markers.Models.Cameras;
using TerraMap.Markers.Models.Routes;

namespace TerraMap.Markers.Clients.Markers
{
    /// <summary>
    /// Shows markers on one map, and moves them smoothly.
    /// </summary>
    public interface IMarkerClient : IAsyncDisposable
    {
        /// <summary>
        /// Occurs when the camera stops following a marker because the user moved the map. An app can
        /// then show a button that calls <see cref="FollowMarkerAsync"/> again.
        /// </summary>
        event EventHandler FollowingStopped;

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

        /// <summary>
        /// Draws the route of a marker, or replaces it. The part that the marker has travelled gets its
        /// own color and grows while the marker moves. A marker that leaves the route by more than 50
        /// meters keeps its progress until it is back. Removing the marker removes its route too.
        /// </summary>
        ValueTask AddOrModifyRouteAsync(MarkerRoute markerRoute, CancellationToken cancellationToken = default);

        /// <summary>
        /// Removes the route of a marker, and keeps the marker.
        /// </summary>
        ValueTask RemoveRouteByMarkerIdAsync(string markerId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Keeps a marker in the middle of the map while it moves, until the user moves the map or
        /// <see cref="StopFollowingAsync"/> is called. Following another marker replaces the first.
        /// </summary>
        ValueTask FollowMarkerAsync(MarkerCamera markerCamera, CancellationToken cancellationToken = default);

        /// <summary>
        /// Leaves the camera where it is, whatever the marker that it followed does next.
        /// </summary>
        ValueTask StopFollowingAsync(CancellationToken cancellationToken = default);
    }
}
