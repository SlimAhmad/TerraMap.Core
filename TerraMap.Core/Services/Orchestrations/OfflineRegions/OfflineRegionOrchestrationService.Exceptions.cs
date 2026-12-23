// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Core.Models.Services.Foundations.OfflineRegions.Exceptions;
using TerraMap.Core.Models.Services.Foundations.Tiles.Exceptions;
using TerraMap.Core.Models.Services.Foundations.TileStorages.Exceptions;
using TerraMap.Core.Models.Services.Orchestrations.OfflineRegions.Exceptions;
using Xeptions;

namespace TerraMap.Core.Services.Orchestrations.OfflineRegions
{
    internal partial class OfflineRegionOrchestrationService
    {
        private delegate ValueTask<T> ReturningFunction<T>();

        private async ValueTask<T> TryCatch<T>(
            ReturningFunction<T> returningFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningFunction();
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested is false)
            {
                var timeoutException =
                    new TimeoutException("The dependency operation timed out.");

                var timeoutOfflineRegionOrchestrationException =
                    new TimeoutOfflineRegionOrchestrationException(
                        message: "Failed offline region orchestration timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutOfflineRegionOrchestrationException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullOfflineRegionOrchestrationException nullOfflineRegionOrchestrationException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullOfflineRegionOrchestrationException);
            }
            catch (InvalidOfflineRegionOrchestrationException invalidOfflineRegionOrchestrationException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidOfflineRegionOrchestrationException);
            }
            catch (NotSupportedOfflineRegionOrchestrationException notSupportedOfflineRegionOrchestrationException)
            {
                throw await CreateAndLogValidationExceptionAsync(notSupportedOfflineRegionOrchestrationException);
            }
            catch (NotFoundOfflineRegionOrchestrationException notFoundOfflineRegionOrchestrationException)
            {
                throw await CreateAndLogValidationExceptionAsync(notFoundOfflineRegionOrchestrationException);
            }
            catch (OfflineRegionValidationException offlineRegionValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    offlineRegionValidationException.InnerException as Xeption);
            }
            catch (TileValidationException tileValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    tileValidationException.InnerException as Xeption);
            }
            catch (TileDependencyValidationException tileDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    tileDependencyValidationException.InnerException as Xeption);
            }
            catch (TileStorageValidationException tileStorageValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    tileStorageValidationException.InnerException as Xeption);
            }
            catch (OfflineRegionDependencyException offlineRegionDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    offlineRegionDependencyException.InnerException as Xeption);
            }
            catch (OfflineRegionServiceException offlineRegionServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    offlineRegionServiceException.InnerException as Xeption);
            }
            catch (TileDependencyException tileDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    tileDependencyException.InnerException as Xeption);
            }
            catch (TileServiceException tileServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    tileServiceException.InnerException as Xeption);
            }
            catch (TileStorageDependencyException tileStorageDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    tileStorageDependencyException.InnerException as Xeption);
            }
            catch (TileStorageServiceException tileStorageServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    tileStorageServiceException.InnerException as Xeption);
            }
            catch (Exception exception)
            {
                var failedOfflineRegionOrchestrationServiceException =
                    new FailedOfflineRegionOrchestrationServiceException(
                        message: "Failed offline region orchestration service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedOfflineRegionOrchestrationServiceException);
            }
        }

        private async ValueTask<OfflineRegionOrchestrationValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var offlineRegionOrchestrationValidationException =
                new OfflineRegionOrchestrationValidationException(
                    message: "Offline region orchestration validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(offlineRegionOrchestrationValidationException);

            return offlineRegionOrchestrationValidationException;
        }

        private async ValueTask<OfflineRegionOrchestrationDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var offlineRegionOrchestrationDependencyValidationException =
                new OfflineRegionOrchestrationDependencyValidationException(
                    message: "Offline region orchestration dependency validation error occurred, fix the " +
                        "errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(offlineRegionOrchestrationDependencyValidationException);

            return offlineRegionOrchestrationDependencyValidationException;
        }

        private async ValueTask<OfflineRegionOrchestrationDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var offlineRegionOrchestrationDependencyException =
                new OfflineRegionOrchestrationDependencyException(
                    message: "Offline region orchestration dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(offlineRegionOrchestrationDependencyException);

            return offlineRegionOrchestrationDependencyException;
        }

        private async ValueTask<OfflineRegionOrchestrationServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var offlineRegionOrchestrationServiceException =
                new OfflineRegionOrchestrationServiceException(
                    message: "Offline region orchestration service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(offlineRegionOrchestrationServiceException);

            return offlineRegionOrchestrationServiceException;
        }
    }
}
