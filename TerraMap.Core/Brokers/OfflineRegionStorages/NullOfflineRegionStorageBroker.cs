// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.OfflineRegions;

namespace TerraMap.Core.Brokers.OfflineRegionStorages
{
    /// <summary>
    /// Stands in for the region storage when the app didn't configure a file.
    /// </summary>
    internal class NullOfflineRegionStorageBroker : IOfflineRegionStorageBroker
    {
        public async ValueTask<OfflineRegion> InsertOrReplaceOfflineRegionAsync(
            OfflineRegion offlineRegion,
            CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException("Offline regions need a tile provider and a tile storage file.");
        }

        public async ValueTask<List<OfflineRegion>> SelectAllOfflineRegionsAsync(
            CancellationToken cancellationToken = default)
        {
            return [];
        }

        public async ValueTask<OfflineRegion> DeleteOfflineRegionAsync(
            OfflineRegion offlineRegion,
            CancellationToken cancellationToken = default)
        {
            return offlineRegion;
        }
    }
}
