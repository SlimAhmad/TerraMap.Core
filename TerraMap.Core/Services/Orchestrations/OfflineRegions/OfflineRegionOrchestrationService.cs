// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.OfflineRegions;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Brokers.DateTimes;
using TerraMap.Core.Brokers.Geometries;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Models.Services.Foundations.Tiles.Exceptions;
using TerraMap.Core.Services.Foundations.OfflineRegions;
using TerraMap.Core.Services.Foundations.Tiles;
using TerraMap.Core.Services.Foundations.TileStorages;

namespace TerraMap.Core.Services.Orchestrations.OfflineRegions
{
    internal partial class OfflineRegionOrchestrationService : IOfflineRegionOrchestrationService
    {
        private const int MaximumTileCount = 1_000_000;
        private const int SavedTileCount = 100;

        private readonly IOfflineRegionService offlineRegionService;
        private readonly ITileService tileService;
        private readonly ITileStorageService tileStorageService;
        private readonly IGeometryBroker geometryBroker;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public OfflineRegionOrchestrationService(
            IOfflineRegionService offlineRegionService,
            ITileService tileService,
            ITileStorageService tileStorageService,
            IGeometryBroker geometryBroker,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.offlineRegionService = offlineRegionService;
            this.tileService = tileService;
            this.tileStorageService = tileStorageService;
            this.geometryBroker = geometryBroker;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<OfflineRegion> DownloadOfflineRegionAsync(
            OfflineRegion offlineRegion,
            IProgress<OfflineRegion> progress,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateOfflineRegionOnDownload(offlineRegion);

            TileCapabilities tileCapabilities =
                await this.tileService.RetrieveTileCapabilitiesAsync(cancellationToken);

            ValidateOfflineDownloadIsAllowed(tileCapabilities);
            List<TileCoordinate> tileCoordinates = await GetTileCoordinatesAsync(offlineRegion);
            ValidateTileCount(tileCoordinates);
            DateTimeOffset createdDate = await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();

            var downloadedOfflineRegion = new OfflineRegion
            {
                Id = offlineRegion.Id,
                Name = offlineRegion.Name,
                Bounds = offlineRegion.Bounds,
                MinimumZoom = offlineRegion.MinimumZoom,
                MaximumZoom = offlineRegion.MaximumZoom,
                TileCount = tileCoordinates.Count,
                CreatedDate = createdDate,
                UpdatedDate = createdDate
            };

            await this.offlineRegionService.AddOfflineRegionAsync(downloadedOfflineRegion, cancellationToken);

            foreach (TileCoordinate[] savedTileCoordinates in tileCoordinates.Chunk(SavedTileCount))
            {
                foreach (TileCoordinate tileCoordinate in savedTileCoordinates)
                {
                    await DownloadTileAsync(tileCoordinate, createdDate, cancellationToken);
                }

                downloadedOfflineRegion = await UpdateProgressAsync(
                    downloadedOfflineRegion,
                    savedTileCoordinates.Length);

                await this.offlineRegionService.AddOfflineRegionAsync(
                    downloadedOfflineRegion,
                    cancellationToken);

                progress?.Report(downloadedOfflineRegion);
            }

            return downloadedOfflineRegion;
        }, cancellationToken);

        public ValueTask<List<OfflineRegion>> RetrieveAllOfflineRegionsAsync(
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.offlineRegionService.RetrieveAllOfflineRegionsAsync(cancellationToken);
        }, cancellationToken);

        public ValueTask<OfflineRegion> RemoveOfflineRegionByIdAsync(
            Guid offlineRegionId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            List<OfflineRegion> offlineRegions =
                await this.offlineRegionService.RetrieveAllOfflineRegionsAsync(cancellationToken);

            OfflineRegion maybeOfflineRegion =
                offlineRegions.Find(offlineRegion => offlineRegion.Id == offlineRegionId);

            ValidateOfflineRegionExists(maybeOfflineRegion, offlineRegionId);
            offlineRegions.Remove(maybeOfflineRegion);
            await RemoveUnsharedTilesAsync(maybeOfflineRegion, offlineRegions, cancellationToken);

            return await this.offlineRegionService.RemoveOfflineRegionAsync(
                maybeOfflineRegion,
                cancellationToken);
        }, cancellationToken);

        private async ValueTask<List<TileCoordinate>> GetTileCoordinatesAsync(OfflineRegion offlineRegion)
        {
            var tileCoordinates = new List<TileCoordinate>();

            for (int zoom = offlineRegion.MinimumZoom; zoom <= offlineRegion.MaximumZoom; zoom++)
            {
                IEnumerable<TileCoordinate> zoomTileCoordinates =
                    await this.geometryBroker.GetTileCoordinatesAsync(offlineRegion.Bounds, zoom);

                int remainingTileCount = MaximumTileCount + 1 - tileCoordinates.Count;
                tileCoordinates.AddRange(zoomTileCoordinates.Take(remainingTileCount));

                if (tileCoordinates.Count > MaximumTileCount)
                {
                    break;
                }
            }

            return tileCoordinates;
        }

        // A tile that is already on disk is kept, so a download that was interrupted continues
        // where it stopped.
        private async ValueTask DownloadTileAsync(
            TileCoordinate tileCoordinate,
            DateTimeOffset currentDate,
            CancellationToken cancellationToken)
        {
            Tile maybeTile =
                await this.tileStorageService.RetrieveTileByCoordinateAsync(
                    tileCoordinate,
                    cancellationToken);

            if (maybeTile is not null
                && (maybeTile.ExpiresDate is null || maybeTile.ExpiresDate > currentDate))
            {
                return;
            }

            try
            {
                Tile tile = await this.tileService.RetrieveTileAsync(tileCoordinate, cancellationToken);
                await this.tileStorageService.AddTileAsync(tile, cancellationToken);
            }
            catch (TileValidationException tileValidationException)
                when (tileValidationException.InnerException is NotFoundTileException)
            {
                // Vector tile sets leave out empty tiles, such as those in the open sea.
            }
        }

        private async ValueTask<OfflineRegion> UpdateProgressAsync(
            OfflineRegion offlineRegion,
            int tileCount)
        {
            return new OfflineRegion
            {
                Id = offlineRegion.Id,
                Name = offlineRegion.Name,
                Bounds = offlineRegion.Bounds,
                MinimumZoom = offlineRegion.MinimumZoom,
                MaximumZoom = offlineRegion.MaximumZoom,
                TileCount = offlineRegion.TileCount,
                DownloadedTileCount = offlineRegion.DownloadedTileCount + tileCount,
                CreatedDate = offlineRegion.CreatedDate,
                UpdatedDate = await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync()
            };
        }

        private async ValueTask RemoveUnsharedTilesAsync(
            OfflineRegion offlineRegion,
            List<OfflineRegion> otherOfflineRegions,
            CancellationToken cancellationToken)
        {
            var sharedTiles = new HashSet<(int Zoom, long X, long Y)>();

            foreach (OfflineRegion otherOfflineRegion in otherOfflineRegions)
            {
                List<TileCoordinate> otherTileCoordinates =
                    await GetTileCoordinatesAsync(otherOfflineRegion);

                sharedTiles.UnionWith(otherTileCoordinates.Select(tileCoordinate =>
                    (tileCoordinate.Zoom, tileCoordinate.X, tileCoordinate.Y)));
            }

            foreach (TileCoordinate tileCoordinate in await GetTileCoordinatesAsync(offlineRegion))
            {
                if (sharedTiles.Contains((tileCoordinate.Zoom, tileCoordinate.X, tileCoordinate.Y)) is false)
                {
                    await this.tileStorageService.RemoveTileByCoordinateAsync(
                        tileCoordinate,
                        cancellationToken);
                }
            }
        }
    }
}
