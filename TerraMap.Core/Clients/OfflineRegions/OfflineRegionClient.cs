// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using TerraMap.Abstractions.OfflineRegions;
using TerraMap.Core.Services.Orchestrations.OfflineRegions;

namespace TerraMap.Core.Clients.OfflineRegions
{
    internal class OfflineRegionClient : IOfflineRegionClient
    {
        private readonly IServiceScopeFactory serviceScopeFactory;

        public OfflineRegionClient(IServiceProvider serviceProvider) =>
            this.serviceScopeFactory = serviceProvider.GetRequiredService<IServiceScopeFactory>();

        public ValueTask<OfflineRegion> DownloadOfflineRegionAsync(
            OfflineRegion offlineRegion,
            IProgress<OfflineRegion> progress,
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(offlineRegionOrchestrationService =>
                offlineRegionOrchestrationService.DownloadOfflineRegionAsync(offlineRegion, progress, cancellationToken));
        }

        public ValueTask<List<OfflineRegion>> RetrieveAllOfflineRegionsAsync(
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(offlineRegionOrchestrationService =>
                offlineRegionOrchestrationService.RetrieveAllOfflineRegionsAsync(cancellationToken));
        }

        public ValueTask<OfflineRegion> RemoveOfflineRegionByIdAsync(
            Guid offlineRegionId,
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(offlineRegionOrchestrationService =>
                offlineRegionOrchestrationService.RemoveOfflineRegionByIdAsync(offlineRegionId, cancellationToken));
        }

        private async ValueTask<T> TryCatchAsync<T>(Func<IOfflineRegionOrchestrationService, ValueTask<T>> returningFunction)
        {
            await using AsyncServiceScope serviceScope =
                this.serviceScopeFactory.CreateAsyncScope();

            IOfflineRegionOrchestrationService offlineRegionOrchestrationService =
                serviceScope.ServiceProvider.GetRequiredService<IOfflineRegionOrchestrationService>();

            return await returningFunction(offlineRegionOrchestrationService);
        }
    }
}
