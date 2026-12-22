// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Tiles;

namespace TerraMap.Core.Services.Foundations.TileMemoryCaches
{
    internal interface ITileMemoryCacheService
    {
        ValueTask<Tile> AddTileAsync(Tile tile, CancellationToken cancellationToken = default);

        ValueTask<Tile> RetrieveTileByCoordinateAsync(
            TileCoordinate tileCoordinate,
            CancellationToken cancellationToken = default);
    }
}
