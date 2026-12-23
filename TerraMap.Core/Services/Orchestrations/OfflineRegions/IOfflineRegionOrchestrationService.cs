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

namespace TerraMap.Core.Services.Orchestrations.OfflineRegions
{
    internal interface IOfflineRegionOrchestrationService
    {
        ValueTask<OfflineRegion> DownloadOfflineRegionAsync(
            OfflineRegion offlineRegion,
            IProgress<OfflineRegion> progress,
            CancellationToken cancellationToken = default);

        ValueTask<List<OfflineRegion>> RetrieveAllOfflineRegionsAsync(
            CancellationToken cancellationToken = default);

        ValueTask<OfflineRegion> RemoveOfflineRegionByIdAsync(
            Guid offlineRegionId,
            CancellationToken cancellationToken = default);
    }
}
