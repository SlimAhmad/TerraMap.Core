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

namespace TerraMap.Providers.OpenStreetMap.Services.Foundations.OpenStreetMapTiles
{
    internal partial class OpenStreetMapTileService : IOpenStreetMapTileService
    {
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
            CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
