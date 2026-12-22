// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Tiles;
using TerraMap.Blazor.Brokers.Loggings;
using TerraMap.Blazor.Brokers.MapTiles;
using TerraMap.Core.Models.Services.Foundations.Capabilities;

namespace TerraMap.Blazor.Services.Foundations.MapTiles
{
    internal partial class MapTileService : IMapTileService
    {
        private readonly IMapTileBroker mapTileBroker;
        private readonly ILoggingBroker loggingBroker;

        public MapTileService(IMapTileBroker mapTileBroker, ILoggingBroker loggingBroker)
        {
            this.mapTileBroker = mapTileBroker;
            this.loggingBroker = loggingBroker;
        }

        public async ValueTask<Tile> RetrieveTileAsync(
            string mapSourceId,
            TileCoordinate tileCoordinate,
            CancellationToken cancellationToken = default)
        {
            return await this.mapTileBroker.GetTileAsync(mapSourceId, tileCoordinate, cancellationToken);
        }
    }
}
