// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Tiles;

namespace TerraMap.Core.Services.Foundations.TileStorages
{
    internal interface ITileStorageService
    {
        ValueTask<Tile> AddTileAsync(Tile tile, CancellationToken cancellationToken = default);

        ValueTask<Tile> RetrieveTileByCoordinateAsync(
            TileCoordinate tileCoordinate,
            CancellationToken cancellationToken = default);

        ValueTask<Tile> RemoveTileByCoordinateAsync(
            TileCoordinate tileCoordinate,
            CancellationToken cancellationToken = default);
    }
}
