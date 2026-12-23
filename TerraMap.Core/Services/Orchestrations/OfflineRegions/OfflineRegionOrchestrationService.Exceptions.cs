// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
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
    }
}
