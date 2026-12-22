// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Tiles;
using TerraMap.Providers.Mapbox.Brokers.DateTimes;
using TerraMap.Providers.Mapbox.Brokers.Loggings;
using TerraMap.Providers.Mapbox.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxTiles
{
    internal partial class MapboxTileService : IMapboxTileService
    {
        private const int MaximumLifetimeInDays = 30;
        private readonly IMapboxBroker mapboxBroker;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public MapboxTileService(
            IMapboxBroker mapboxBroker,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.mapboxBroker = mapboxBroker;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<Tile> RetrieveTileAsync(
            TileCoordinate tileCoordinate,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateTileCoordinateOnRetrieve(tileCoordinate);

            MapboxTile mapboxTile =
                await this.mapboxBroker.GetTileAsync(
                    tileCoordinate.Zoom,
                    tileCoordinate.X,
                    tileCoordinate.Y,
                    cancellationToken);

            DateTimeOffset currentDate = await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();

            return MapToTile(mapboxTile, tileCoordinate, currentDate);
        }, cancellationToken);

        private static Tile MapToTile(
            MapboxTile mapboxTile,
            TileCoordinate tileCoordinate,
            DateTimeOffset currentDate)
        {
            return new Tile
            {
                Coordinate = tileCoordinate,
                Content = mapboxTile.Content,
                ContentType = mapboxTile.ContentType,
                EntityTag = mapboxTile.EntityTag,
                ExpiresDate = GetExpiresDate(mapboxTile, currentDate)
            };
        }

        // Mapbox's terms let a device keep a tile for thirty days at most.
        private static DateTimeOffset? GetExpiresDate(
            MapboxTile mapboxTile,
            DateTimeOffset currentDate)
        {
            if (mapboxTile.IsCachingForbidden)
            {
                return currentDate;
            }

            DateTimeOffset latestDate = currentDate.AddDays(MaximumLifetimeInDays);

            DateTimeOffset? expiresDate = mapboxTile.MaximumAge is TimeSpan maximumAge
                ? currentDate + maximumAge - (mapboxTile.Age ?? TimeSpan.Zero)
                : mapboxTile.ExpiresDate;

            return expiresDate > latestDate ? latestDate : expiresDate;
        }
    }
}
