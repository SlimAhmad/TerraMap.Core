// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Brokers.TileStorages;

namespace TerraMap.Core.Services.Foundations.TileStorages
{
    internal partial class TileStorageService : ITileStorageService
    {
        private readonly ITileStorageBroker tileStorageBroker;
        private readonly ILoggingBroker loggingBroker;

        public TileStorageService(
            ITileStorageBroker tileStorageBroker,
            ILoggingBroker loggingBroker)
        {
            this.tileStorageBroker = tileStorageBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<Tile> AddTileAsync(Tile tile, CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateTileOnAdd(tile);

            return await this.tileStorageBroker.InsertOrReplaceTileAsync(tile, cancellationToken);
        }, cancellationToken);

        public async ValueTask<Tile> RetrieveTileByCoordinateAsync(
            TileCoordinate tileCoordinate,
            CancellationToken cancellationToken = default)
        {
            return await this.tileStorageBroker.SelectTileByCoordinateAsync(tileCoordinate, cancellationToken);
        }
    }
}
