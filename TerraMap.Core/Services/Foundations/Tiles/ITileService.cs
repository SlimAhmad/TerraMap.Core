// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Tiles;

namespace TerraMap.Core.Services.Foundations.Tiles
{
    internal interface ITileService
    {
        ValueTask<TileCapabilities> RetrieveTileCapabilitiesAsync(CancellationToken cancellationToken = default);

        ValueTask<Tile> RetrieveTileAsync(
            TileCoordinate tileCoordinate,
            CancellationToken cancellationToken = default);
    }
}
