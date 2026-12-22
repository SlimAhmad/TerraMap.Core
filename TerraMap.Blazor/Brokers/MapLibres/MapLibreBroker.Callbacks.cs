// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Microsoft.JSInterop;
using TerraMap.Abstractions.Maps;
using TerraMap.Blazor.Models.Brokers.MapLibres;
using TerraMap.Rendering.MapLibre.Styles;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Blazor.Brokers.MapLibres
{
    internal partial class MapLibreBroker
    {
        [JSInvokable]
        public async Task<byte[]> GetTileAsync(string address)
        {
            SceneTileResponse sceneTileResponse =
                await this.tileRequestHandler(TileAddress.Parse(address), CancellationToken.None);

            // The bridge reports a missing answer to MapLibre as a tile that failed.
            return sceneTileResponse.IsSuccessful
                ? sceneTileResponse.Content ?? []
                : null;
        }

        [JSInvokable]
        public async Task OnCameraChangedAsync(WebCamera webCamera) =>
            this.cameraChangeHandler(CreateMapCamera(webCamera));

        [JSInvokable]
        public async Task OnTappedAsync(double x, double y) =>
            await this.tapHandler(new ScreenPoint(x, y));
    }
}
