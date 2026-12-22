// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Models.Services.Foundations.Capabilities;
using TerraMap.Rendering.MapLibre.Brokers.Loggings;
using TerraMap.Rendering.MapLibre.Brokers.MapTiles;

namespace TerraMap.Rendering.MapLibre.Services.Foundations.MapTiles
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

        public ValueTask<Tile> RetrieveTileAsync(
            string mapSourceId,
            TileCoordinate tileCoordinate,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateOnRetrieveTile(mapSourceId, tileCoordinate);

            return await this.mapTileBroker.GetTileAsync(mapSourceId, tileCoordinate, cancellationToken);
        },
        cancellationToken);

        public ValueTask<TileCapabilities> RetrieveTileCapabilitiesAsync(
            string mapSourceId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateMapSourceId(mapSourceId);

            MapCapabilities mapCapabilities =
                await this.mapTileBroker.GetMapCapabilitiesAsync(mapSourceId, cancellationToken);

            return mapCapabilities.Tiles;
        },
        cancellationToken);
    }
}
