// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Annotations;
using TerraMap.Markers.Models.Services.Foundations.MarkerMovements;

namespace TerraMap.Markers.Services.Foundations.MarkerMovements
{
    internal interface IMarkerMovementService
    {
        /// <summary>
        /// Starts to move markers from where they are now, and returns them as they will be at the end.
        /// </summary>
        ValueTask<MarkerFrame> AddOrModifyMarkersAsync(
            List<MarkerAnnotation> markers,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns all markers as they are now.
        /// </summary>
        ValueTask<MarkerFrame> RetrieveCurrentMarkerFrameAsync(CancellationToken cancellationToken = default);

        ValueTask RemoveMarkerByIdAsync(string markerId, CancellationToken cancellationToken = default);
    }
}
