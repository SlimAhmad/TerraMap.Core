// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.OfflineRegions;

namespace TerraMap.Core.Tests.Acceptance.Brokers
{
    public partial class ClientBroker
    {
        public async ValueTask<OfflineRegion> DownloadOfflineRegionAsync(
            OfflineRegion offlineRegion,
            CancellationToken cancellationToken)
        {
            return await this.terraMapClient.OfflineRegionClient.DownloadOfflineRegionAsync(
                offlineRegion,
                progress: null,
                cancellationToken);
        }

        public async ValueTask<List<OfflineRegion>> RetrieveAllOfflineRegionsAsync(
            CancellationToken cancellationToken)
        {
            return await this.terraMapClient.OfflineRegionClient.RetrieveAllOfflineRegionsAsync(
                cancellationToken);
        }

        public async ValueTask<OfflineRegion> RemoveOfflineRegionByIdAsync(
            Guid offlineRegionId,
            CancellationToken cancellationToken)
        {
            return await this.terraMapClient.OfflineRegionClient.RemoveOfflineRegionByIdAsync(
                offlineRegionId,
                cancellationToken);
        }
    }
}
