// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Blazor.Brokers.WebMaps
{
    internal partial interface IWebMapBroker
    {
        ValueTask<List<MapStyle>> SelectAllStylesAsync();
        ValueTask<bool> SelectIsMapboxStyleSupportedAsync();
        ValueTask UpdateStyleAsync(SceneStyle sceneStyle, CancellationToken cancellationToken = default);

        ValueTask UpdateStyleOptionsAsync(
            MapStyleOptions mapStyleOptions,
            CancellationToken cancellationToken = default);
    }
}
