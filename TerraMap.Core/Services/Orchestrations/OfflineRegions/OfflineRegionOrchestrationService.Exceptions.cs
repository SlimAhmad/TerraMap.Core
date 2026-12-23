// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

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

        private async ValueTask<T> TryCatch<T>(ReturningFunction<T> returningFunction)
        {
            try
            {
                return await returningFunction();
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
                    message: "Offline region orchestration dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(offlineRegionOrchestrationDependencyValidationException);

            return offlineRegionOrchestrationDependencyValidationException;
        }
    }
}
