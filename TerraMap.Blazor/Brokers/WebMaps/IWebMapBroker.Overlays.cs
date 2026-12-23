// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Blazor.Models.Renderers;

namespace TerraMap.Blazor.Brokers.WebMaps
{
    internal partial interface IWebMapBroker
    {
        ValueTask ListenToOverlayMovesAsync(Action<WebMapOverlayMovedEventArgs> overlayMoveHandler);
        ValueTask UpdateOverlayAsync(WebMapOverlay webMapOverlay, CancellationToken cancellationToken = default);
        ValueTask DeleteOverlayByIdAsync(string webMapOverlayId, CancellationToken cancellationToken = default);
    }
}
