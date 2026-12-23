// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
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
            CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
