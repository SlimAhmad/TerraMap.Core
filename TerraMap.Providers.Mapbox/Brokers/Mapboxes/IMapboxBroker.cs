// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Brokers.Mapboxes
{
    internal partial interface IMapboxBroker
    {
        ValueTask<MapboxTile> GetTileAsync(
            int zoom,
            long x,
            long y,
            CancellationToken cancellationToken = default);
    }
}
