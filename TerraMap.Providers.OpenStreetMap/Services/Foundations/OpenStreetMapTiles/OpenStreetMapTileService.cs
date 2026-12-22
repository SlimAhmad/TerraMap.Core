// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Tiles;
using TerraMap.Providers.OpenStreetMap.Brokers.DateTimes;
using TerraMap.Providers.OpenStreetMap.Brokers.Loggings;
using TerraMap.Providers.OpenStreetMap.Brokers.OpenStreetMaps;
using TerraMap.Providers.OpenStreetMap.Models.Brokers.OpenStreetMaps;

namespace TerraMap.Providers.OpenStreetMap.Services.Foundations.OpenStreetMapTiles
{
    internal partial class OpenStreetMapTileService : IOpenStreetMapTileService
    {
        private const int DefaultLifetimeInDays = 7;
        private readonly IOpenStreetMapBroker openStreetMapBroker;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public OpenStreetMapTileService(
            IOpenStreetMapBroker openStreetMapBroker,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.openStreetMapBroker = openStreetMapBroker;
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

            OpenStreetMapTile openStreetMapTile =
                await this.openStreetMapBroker.GetTileAsync(
                    tileCoordinate.Zoom,
                    tileCoordinate.X,
                    tileCoordinate.Y,
                    cancellationToken);

            DateTimeOffset currentDate = await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();

            return MapToTile(openStreetMapTile, tileCoordinate, currentDate);
        }, cancellationToken);

        private static Tile MapToTile(
            OpenStreetMapTile openStreetMapTile,
            TileCoordinate tileCoordinate,
            DateTimeOffset currentDate)
        {
            return new Tile
            {
                Coordinate = tileCoordinate,
                Content = openStreetMapTile.Content,
                ContentType = openStreetMapTile.ContentType,
                EntityTag = openStreetMapTile.EntityTag,
                ExpiresDate = GetExpiresDate(openStreetMapTile, currentDate)
            };
        }

        // The OpenStreetMap tile policy asks apps to follow the cache headers, and to keep tiles
        // for at least seven days when there are none.
        private static DateTimeOffset GetExpiresDate(
            OpenStreetMapTile openStreetMapTile,
            DateTimeOffset currentDate)
        {
            if (openStreetMapTile.IsCachingForbidden)
            {
                return currentDate;
            }

            if (openStreetMapTile.MaximumAge is TimeSpan maximumAge)
            {
                return currentDate + maximumAge - (openStreetMapTile.Age ?? TimeSpan.Zero);
            }

            return openStreetMapTile.ExpiresDate ?? currentDate.AddDays(DefaultLifetimeInDays);
        }
    }
}
