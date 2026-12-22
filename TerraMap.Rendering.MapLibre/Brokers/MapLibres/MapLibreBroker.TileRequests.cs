// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes;
using TerraMap.Rendering.MapLibre.Styles;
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
                    Status = sceneTileResponse.IsSuccessful
                        ? Native.ResourceResponseStatus.Ok
                        : Native.ResourceResponseStatus.Error,

                    ErrorReason = Native.ResourceErrorReason.Server,
                    Bytes = ImmutableCollectionsMarshal.AsImmutableArray(sceneTileResponse.Content ?? []),
                    NoStore = true
                });
            }
        }
    }
}
