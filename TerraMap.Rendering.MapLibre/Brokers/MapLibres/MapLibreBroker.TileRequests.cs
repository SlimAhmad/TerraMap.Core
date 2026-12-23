// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Rendering.MapLibre.Styles;
using TerraMap.Rendering.MapLibre.Styles.Models;
using Native = Maplibre.NativeFfi;

namespace TerraMap.Rendering.MapLibre.Brokers.MapLibres
{
    internal partial class MapLibreBroker
    {
        private Native.ResourceProvider CreateResourceProvider()
        {
            return new Native.ResourceProvider
            {
                Callback = (request, requestHandle) => _ = CompleteTileRequestAsync(request, requestHandle),
                Routes = [new Native.ResourceRoute(Native.ResourceKindFlag.Tile, TileAddress.Prefix)]
            };
        }

        private async Task CompleteTileRequestAsync(
            Native.ResourceRequestInfo request,
            Native.ResourceRequestHandle requestHandle)
        {
            using (requestHandle)
            using (var cancellationTokenSource = new CancellationTokenSource())
            {
                requestHandle.SetCancelCallback(
                    new Native.ResourceRequestCancelHandler(cancellationTokenSource.Cancel));

                SceneTileResponse sceneTileResponse = await this.tileRequestHandler(
                    TileAddress.Parse(request.RequestedUrl),
                    cancellationTokenSource.Token);

                requestHandle.Complete(new Native.ResourceResponse
                {
                    Status = GetResponseStatus(sceneTileResponse),

                    ErrorReason = Native.ResourceErrorReason.Server,
                    Bytes = ImmutableCollectionsMarshal.AsImmutableArray(sceneTileResponse.Content ?? []),
                    NoStore = true
                });
            }
        }

        private static Native.ResourceResponseStatus GetResponseStatus(SceneTileResponse sceneTileResponse)
        {
            return sceneTileResponse switch
            {
                { IsSuccessful: false } => Native.ResourceResponseStatus.Error,
                { Content: null or { Length: 0 } } => Native.ResourceResponseStatus.NoContent,
                _ => Native.ResourceResponseStatus.Ok
            };
        }
    }
}
