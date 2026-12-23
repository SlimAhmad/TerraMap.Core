// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.OfflineRegions;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Brokers.OfflineRegionStorages;

namespace TerraMap.Core.Services.Foundations.OfflineRegions
{
    internal partial class OfflineRegionService : IOfflineRegionService
    {
        private readonly IOfflineRegionStorageBroker offlineRegionStorageBroker;
        private readonly ILoggingBroker loggingBroker;

        public OfflineRegionService(
            IOfflineRegionStorageBroker offlineRegionStorageBroker,
            ILoggingBroker loggingBroker)
        {
            this.offlineRegionStorageBroker = offlineRegionStorageBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<OfflineRegion> AddOfflineRegionAsync(
            OfflineRegion offlineRegion,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateOfflineRegionOnAdd(offlineRegion);


            return await this.offlineRegionStorageBroker.InsertOrReplaceOfflineRegionAsync(
                offlineRegion,
                cancellationToken);
        }, cancellationToken);

        public ValueTask<List<OfflineRegion>> RetrieveAllOfflineRegionsAsync(
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.offlineRegionStorageBroker.SelectAllOfflineRegionsAsync(cancellationToken);
        }, cancellationToken);

        public ValueTask<OfflineRegion> RemoveOfflineRegionAsync(
            OfflineRegion offlineRegion,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateOfflineRegionIsNotNull(offlineRegion);

            return await this.offlineRegionStorageBroker.DeleteOfflineRegionAsync(offlineRegion, cancellationToken);
        }, cancellationToken);
    }
}
