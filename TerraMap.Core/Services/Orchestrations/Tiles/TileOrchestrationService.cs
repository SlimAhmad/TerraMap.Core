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
            CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
