// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Providers.OpenStreetMap.Models.Brokers.OpenStreetMaps;

namespace TerraMap.Providers.OpenStreetMap.Brokers.OpenStreetMaps
{
    internal interface IOpenStreetMapBroker
    {
        ValueTask<OpenStreetMapTile> GetTileAsync(
            int zoom,
            long x,
            long y,
            CancellationToken cancellationToken = default);
    }
}
