// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Annotations;

namespace TerraMap.Rendering.Mapbox.Brokers.Mapboxes
{
    internal partial interface IMapboxBroker
    {
        ValueTask<List<MapImage>> SelectAllImagesAsync();
        ValueTask UpdateImageAsync(MapImage mapImage, CancellationToken cancellationToken = default);
    }
}
