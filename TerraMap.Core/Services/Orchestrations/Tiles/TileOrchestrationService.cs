// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Brokers.DateTimes;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Models.Services.Foundations.Tiles.Exceptions;
using TerraMap.Core.Models.Services.Foundations.TileStorages.Exceptions;
using TerraMap.Core.Services.Foundations.TileMemoryCaches;
using TerraMap.Core.Services.Foundations.Tiles;
using TerraMap.Core.Services.Foundations.TileStorages;

namespace TerraMap.Core.Services.Orchestrations.Tiles
{
    internal partial class TileOrchestrationService : ITileOrchestrationService
    {
        private readonly ITileService tileService;
        private readonly ITileMemoryCacheService tileMemoryCacheService;
        private readonly ITileStorageService tileStorageService;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public TileOrchestrationService(
            ITileService tileService,
            ITileMemoryCacheService tileMemoryCacheService,
            ITileStorageService tileStorageService,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.tileService = tileService;
            this.tileMemoryCacheService = tileMemoryCacheService;
            this.tileStorageService = tileStorageService;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<Tile> RetrieveTileAsync(
            TileCoordinate tileCoordinate,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateTileCoordinateIsNotNull(tileCoordinate);
            DateTimeOffset currentDate = await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();

            Tile maybeCachedTile =
                await this.tileMemoryCacheService.RetrieveTileByCoordinateAsync(
                    tileCoordinate,
                    cancellationToken);

            if (IsReusable(maybeCachedTile, currentDate))
            {
                return maybeCachedTile;
            }

            TileCapabilities tileCapabilities =
                await this.tileService.RetrieveTileCapabilitiesAsync(cancellationToken);

            return tileCapabilities.IsPersistentCachingAllowed
                ? await RetrieveStoredOrProvidedTileAsync(tileCoordinate, currentDate, cancellationToken)
                : await RetrieveProvidedTileAsync(tileCoordinate, currentDate, cancellationToken);
        }, cancellationToken);

        private async ValueTask<Tile> RetrieveStoredOrProvidedTileAsync(
            TileCoordinate tileCoordinate,
            DateTimeOffset currentDate,
            CancellationToken cancellationToken)
        {
            Tile maybeStoredTile =
                await RetrieveStoredTileAsync(tileCoordinate, cancellationToken);

            if (IsReusable(maybeStoredTile, currentDate))
            {
                return await this.tileMemoryCacheService.AddTileAsync(maybeStoredTile, cancellationToken);
            }

            try
            {
                Tile providedTile =
                    await RetrieveProvidedTileAsync(tileCoordinate, currentDate, cancellationToken);

                if (providedTile.ExpiresDate > currentDate)
                {
                    await AddStoredTileAsync(providedTile, cancellationToken);
                }

                return providedTile;
            }
            catch (TileDependencyException) when (maybeStoredTile is not null)
            {
                // Without a network an old tile is better than none. The tile service has already
                // logged the failure.
                return maybeStoredTile;
            }
        }

        private async ValueTask<Tile> RetrieveProvidedTileAsync(
            TileCoordinate tileCoordinate,
            DateTimeOffset currentDate,
            CancellationToken cancellationToken)
        {
            Tile providedTile = await this.tileService.RetrieveTileAsync(tileCoordinate, cancellationToken);

            if (IsReusable(providedTile, currentDate))
            {
                await this.tileMemoryCacheService.AddTileAsync(providedTile, cancellationToken);
            }

            return providedTile;
        }

        // The map must keep working when the disk is full or the file is locked or damaged. The
        // storage service has already logged the failure, so it only counts as a cache miss here.
        private async ValueTask<Tile> RetrieveStoredTileAsync(
            TileCoordinate tileCoordinate,
            CancellationToken cancellationToken)
        {
            try
            {
                return await this.tileStorageService.RetrieveTileByCoordinateAsync(
                    tileCoordinate,
                    cancellationToken);
            }
            catch (Exception exception)
                when (exception is TileStorageDependencyException or TileStorageServiceException)
            {
                return null;
            }
        }

        private async ValueTask AddStoredTileAsync(Tile tile, CancellationToken cancellationToken)
        {
            try
            {
                await this.tileStorageService.AddTileAsync(tile, cancellationToken);
            }
            catch (Exception exception)
                when (exception is TileStorageDependencyException or TileStorageServiceException)
            { }
        }

        private static bool IsReusable(Tile maybeTile, DateTimeOffset currentDate)
        {
            return maybeTile is not null
                && (maybeTile.ExpiresDate is null || maybeTile.ExpiresDate > currentDate);
        }
    }
}
