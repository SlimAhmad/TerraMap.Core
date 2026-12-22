// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Models.Services.Foundations.Capabilities;
using TerraMap.Rendering.Raster.Brokers.Loggings;
using TerraMap.Rendering.Raster.Brokers.RasterTiles;

namespace TerraMap.Rendering.Raster.Services.Foundations.RasterTiles
{
    internal partial class RasterTileService : IRasterTileService
    {
        private readonly IRasterTileBroker rasterTileBroker;
        private readonly ILoggingBroker loggingBroker;

        public RasterTileService(IRasterTileBroker rasterTileBroker, ILoggingBroker loggingBroker)
        {
            this.rasterTileBroker = rasterTileBroker;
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

            return await this.rasterTileBroker.GetTileAsync(mapSourceId, tileCoordinate, cancellationToken);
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
                await this.rasterTileBroker.GetMapCapabilitiesAsync(mapSourceId, cancellationToken);

            return mapCapabilities.Tiles;
        },
        cancellationToken);
    }
}
