// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.OfflineRegions;

namespace TerraMap.Core.Brokers.OfflineRegionStorages
{
    internal interface IOfflineRegionStorageBroker
    {
        ValueTask<OfflineRegion> InsertOrReplaceOfflineRegionAsync(
            OfflineRegion offlineRegion,
            CancellationToken cancellationToken = default);

        ValueTask<List<OfflineRegion>> SelectAllOfflineRegionsAsync(
            CancellationToken cancellationToken = default);

        ValueTask<OfflineRegion> DeleteOfflineRegionAsync(
            OfflineRegion offlineRegion,
            CancellationToken cancellationToken = default);
    }
}
