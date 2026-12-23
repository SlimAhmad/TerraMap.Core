// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Microsoft.JSInterop;
using TerraMap.Abstractions.Maps;
using TerraMap.Blazor.Models.Brokers.WebMaps;
using TerraMap.Rendering.MapLibre.Styles;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Blazor.Brokers.WebMaps
{
    internal partial class WebMapBroker
    {
        [JSInvokable]
        public async Task<byte[]> GetTileAsync(string address)
        {
            SceneTileResponse sceneTileResponse =
                await this.tileRequestHandler(TileAddress.Parse(address), CancellationToken.None);

            // The bridge reports a missing answer to the map as a tile that failed.
            return sceneTileResponse.IsSuccessful
                ? sceneTileResponse.Content ?? []
                : null;
        }

        [JSInvokable]
        public async Task OnCameraChangedAsync(WebCamera webCamera) =>
            this.cameraChangeHandler(CreateMapCamera(webCamera));

        [JSInvokable]
        public async Task OnGesturedAsync() =>
            this.gestureHandler();

        [JSInvokable]
        public async Task OnTileFailedAsync(string sourceId, int? statusCode)
        {
            this.tileFailureHandler?.Invoke(
                new MapTileFailure
                {
                    SourceId = sourceId,
                    StatusCode = statusCode
                });
        }

        [JSInvokable]
        public async Task OnTappedAsync(double x, double y) =>
            await this.tapHandler(new ScreenPoint(x, y));
    }
}
