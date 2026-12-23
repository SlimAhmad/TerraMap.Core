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
using TerraMap.Core.Models.Clients.OfflineRegions.Exceptions;
using TerraMap.Core.Models.Services.Orchestrations.OfflineRegions.Exceptions;
using TerraMap.Core.Services.Orchestrations.OfflineRegions;
using Xeptions;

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
                offlineRegionOrchestrationService.DownloadOfflineRegionAsync(
                    offlineRegion,
                    progress,
                    cancellationToken));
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

        private async ValueTask<T> TryCatchAsync<T>(
            Func<IOfflineRegionOrchestrationService, ValueTask<T>> returningFunction)
        {
            try
            {
                await using AsyncServiceScope serviceScope =
                    this.serviceScopeFactory.CreateAsyncScope();

                IOfflineRegionOrchestrationService offlineRegionOrchestrationService =
                    serviceScope.ServiceProvider.GetRequiredService<IOfflineRegionOrchestrationService>();

                return await returningFunction(offlineRegionOrchestrationService);
            }
            catch (OfflineRegionOrchestrationValidationException offlineRegionOrchestrationValidationException)
            {
                throw CreateOfflineRegionClientValidationException(
                    offlineRegionOrchestrationValidationException.InnerException as Xeption);
            }
            catch (OfflineRegionOrchestrationDependencyValidationException
                offlineRegionOrchestrationDependencyValidationException)
            {
                throw CreateOfflineRegionClientValidationException(
                    offlineRegionOrchestrationDependencyValidationException.InnerException as Xeption);
            }
            catch (OfflineRegionOrchestrationDependencyException offlineRegionOrchestrationDependencyException)
            {
                throw CreateOfflineRegionClientDependencyException(
                    offlineRegionOrchestrationDependencyException.InnerException as Xeption);
            }
            catch (OfflineRegionOrchestrationServiceException offlineRegionOrchestrationServiceException)
            {
                throw CreateOfflineRegionClientDependencyException(
                    offlineRegionOrchestrationServiceException.InnerException as Xeption);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception exception)
            {
                throw CreateOfflineRegionClientServiceException(exception);
            }
        }

        private static OfflineRegionClientValidationException CreateOfflineRegionClientValidationException(
            Xeption innerException)
        {
            return new OfflineRegionClientValidationException(
                message: "Offline region client validation error occurred, fix the errors and try again.",
                innerException: innerException,
                data: innerException.Data);
        }

        private static OfflineRegionClientDependencyException CreateOfflineRegionClientDependencyException(
            Xeption innerException)
        {
            return new OfflineRegionClientDependencyException(
                message: "Offline region client dependency error occurred, contact support.",
                innerException: innerException,
                data: innerException.Data);
        }

        private static OfflineRegionClientServiceException CreateOfflineRegionClientServiceException(
            Exception exception)
        {
            Xeption innerException =
                exception as Xeption ?? new Xeption(exception.Message, exception);

            return new OfflineRegionClientServiceException(
                message: "Offline region client service error occurred, contact support.",
                innerException: innerException,
                data: exception.Data);
        }
    }
}
