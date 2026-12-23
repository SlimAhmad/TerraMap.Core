// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Tiles;

namespace TerraMap.Core.Brokers.TileStorages
{
    /// <summary>
    /// Stands in for the tile storage when the app didn't configure a file. It keeps nothing.
    /// </summary>
    internal class NullTileStorageBroker : ITileStorageBroker
    {
        public async ValueTask<Tile> InsertOrReplaceTileAsync(
            Tile tile,
            CancellationToken cancellationToken = default)
        {
            return tile;
        }

        public async ValueTask<Tile> SelectTileByCoordinateAsync(
            TileCoordinate tileCoordinate,
            CancellationToken cancellationToken = default)
        {
            return null;
        }

        public async ValueTask<Tile> DeleteTileAsync(
            Tile tile,
            CancellationToken cancellationToken = default) =>
                tile;
    }
}
