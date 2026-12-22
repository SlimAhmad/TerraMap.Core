// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Models.Services.Foundations.Capabilities;

namespace TerraMap.Rendering.MapLibre.Brokers.MapTiles
{
    internal interface IMapTileBroker
    {
        ValueTask<Tile> GetTileAsync(
            string mapSourceId,
            TileCoordinate tileCoordinate,
            CancellationToken cancellationToken = default);

        ValueTask<MapCapabilities> GetMapCapabilitiesAsync(
            string mapSourceId,
            CancellationToken cancellationToken = default);
    }
}
