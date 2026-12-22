// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Microsoft.JSInterop;
using TerraMap.Abstractions.Annotations;

namespace TerraMap.Blazor.Brokers.WebMaps
{
    internal partial class WebMapBroker
    {
        public ValueTask UpdateImageAsync(MapImage mapImage, CancellationToken cancellationToken = default)
        {
            return this.map.InvokeVoidAsync(
                "updateImage",
                cancellationToken,
                mapImage.Id,
                mapImage.Content,
                mapImage.PixelRatio);
        }
    }
}
