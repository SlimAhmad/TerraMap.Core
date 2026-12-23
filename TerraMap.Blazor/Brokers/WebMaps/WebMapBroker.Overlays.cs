// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.JSInterop;
using TerraMap.Abstractions.Geometries;
using TerraMap.Blazor.Models.Renderers;

namespace TerraMap.Blazor.Brokers.WebMaps
{
    internal partial class WebMapBroker
    {
        private Action<WebMapOverlayMovedEventArgs> overlayMoveHandler;

        public async ValueTask ListenToOverlayMovesAsync(Action<WebMapOverlayMovedEventArgs> overlayMoveHandler) =>
            this.overlayMoveHandler = overlayMoveHandler;

        public ValueTask UpdateOverlayAsync(
            WebMapOverlay webMapOverlay,
            CancellationToken cancellationToken = default)
        {
            return this.map.InvokeVoidAsync(
                "updateOverlay",
                cancellationToken,
                webMapOverlay.Id,
                webMapOverlay.Element,
                webMapOverlay.Anchor,
                webMapOverlay.IsDraggable);
        }

        public ValueTask DeleteOverlayByIdAsync(
            string webMapOverlayId,
            CancellationToken cancellationToken = default)
        {
            return this.map.InvokeVoidAsync("deleteOverlay", cancellationToken, webMapOverlayId);
        }

        [JSInvokable]
        public async Task OnOverlayMovedAsync(string webMapOverlayId, Coordinate coordinate, bool isFinished)
        {
            this.overlayMoveHandler(
                new WebMapOverlayMovedEventArgs(webMapOverlayId, coordinate, isFinished));
        }
    }
}
