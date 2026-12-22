// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Tiles;

namespace TerraMap.Core.Brokers.TileMemoryCaches
{
    internal interface ITileMemoryCacheBroker
    {
        ValueTask<Tile> SetTileAsync(Tile tile, CancellationToken cancellationToken = default);

        ValueTask<Tile> GetTileAsync(
            TileCoordinate tileCoordinate,
            CancellationToken cancellationToken = default);
    }
}
