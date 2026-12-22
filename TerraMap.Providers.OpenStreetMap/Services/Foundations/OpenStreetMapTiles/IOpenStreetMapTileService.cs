// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Tiles;

namespace TerraMap.Providers.OpenStreetMap.Services.Foundations.OpenStreetMapTiles
{
    internal interface IOpenStreetMapTileService
    {
        ValueTask<Tile> RetrieveTileAsync(
            TileCoordinate tileCoordinate,
            CancellationToken cancellationToken = default);
    }
}
