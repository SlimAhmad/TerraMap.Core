// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Brokers.TileMemoryCaches;

namespace TerraMap.Core.Services.Foundations.TileMemoryCaches
{
    internal partial class TileMemoryCacheService : ITileMemoryCacheService
    {
        private readonly ITileMemoryCacheBroker tileMemoryCacheBroker;
        private readonly ILoggingBroker loggingBroker;

        public TileMemoryCacheService(
            ITileMemoryCacheBroker tileMemoryCacheBroker,
            ILoggingBroker loggingBroker)
        {
            this.tileMemoryCacheBroker = tileMemoryCacheBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<Tile> AddTileAsync(Tile tile, CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateTileOnAdd(tile);

            return await this.tileMemoryCacheBroker.SetTileAsync(tile, cancellationToken);
        }, cancellationToken);

        public ValueTask<Tile> RetrieveTileByCoordinateAsync(
            TileCoordinate tileCoordinate,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateTileCoordinateIsNotNull(tileCoordinate);

            return await this.tileMemoryCacheBroker.GetTileAsync(tileCoordinate, cancellationToken);
        }, cancellationToken);
    }
}
