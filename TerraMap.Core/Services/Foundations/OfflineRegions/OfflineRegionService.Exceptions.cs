// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using TerraMap.Core.Models.Services.Foundations.OfflineRegions.Exceptions;
using Xeptions;

namespace TerraMap.Core.Services.Foundations.OfflineRegions
{
    internal partial class OfflineRegionService
    {
        private delegate ValueTask<T> ReturningFunction<T>();

        private async ValueTask<T> TryCatch<T>(ReturningFunction<T> returningFunction)
        {
            try
            {
                return await returningFunction();
            }
            catch (NullOfflineRegionException nullOfflineRegionException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullOfflineRegionException);
            }
            catch (InvalidOfflineRegionException invalidOfflineRegionException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidOfflineRegionException);
            }
            catch (NotSupportedException notSupportedException)
            {
                var notSupportedOfflineRegionException =
                    new NotSupportedOfflineRegionException(
                        message: "Offline regions are not supported, set a tile provider and a tile storage file.",
                        innerException: notSupportedException,
                        data: notSupportedException.Data);

                throw await CreateAndLogValidationExceptionAsync(notSupportedOfflineRegionException);
            }
        }

        private async ValueTask<OfflineRegionValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var offlineRegionValidationException =
                new OfflineRegionValidationException(
                    message: "Offline region validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(offlineRegionValidationException);

            return offlineRegionValidationException;
        }
    }
}
