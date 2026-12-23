// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Tiles;

namespace TerraMap.Core.Brokers.TileStorages
{
    internal interface ITileStorageBroker
    {
        ValueTask<Tile> InsertOrReplaceTileAsync(Tile tile, CancellationToken cancellationToken = default);

        ValueTask<Tile> SelectTileByCoordinateAsync(
            TileCoordinate tileCoordinate,
            CancellationToken cancellationToken = default);

        ValueTask<Tile> DeleteTileAsync(Tile tile, CancellationToken cancellationToken = default);
    }
}
