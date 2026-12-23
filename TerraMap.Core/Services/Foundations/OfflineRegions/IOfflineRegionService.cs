// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.OfflineRegions;

namespace TerraMap.Core.Services.Foundations.OfflineRegions
{
    internal interface IOfflineRegionService
    {
        ValueTask<OfflineRegion> AddOfflineRegionAsync(
            OfflineRegion offlineRegion,
            CancellationToken cancellationToken = default);

        ValueTask<List<OfflineRegion>> RetrieveAllOfflineRegionsAsync(
            CancellationToken cancellationToken = default);

        ValueTask<OfflineRegion> RemoveOfflineRegionAsync(
            OfflineRegion offlineRegion,
            CancellationToken cancellationToken = default);
    }
}
