// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Tiles;

namespace TerraMap.Rendering.Raster.Services.Foundations.RasterTiles
{
    internal interface IRasterTileService
    {
        ValueTask<Tile> RetrieveTileAsync(
            string mapSourceId,
            TileCoordinate tileCoordinate,
            CancellationToken cancellationToken = default);

        ValueTask<TileCapabilities> RetrieveTileCapabilitiesAsync(
            string mapSourceId,
            CancellationToken cancellationToken = default);
    }
}
