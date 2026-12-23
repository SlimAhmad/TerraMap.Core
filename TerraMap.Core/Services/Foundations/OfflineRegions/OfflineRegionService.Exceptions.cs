// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Core.Models.Services.Foundations.OfflineRegions.Exceptions;
using Xeptions;

namespace TerraMap.Core.Services.Foundations.OfflineRegions
{
    internal partial class OfflineRegionService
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

                var timeoutOfflineRegionException =
                    new TimeoutOfflineRegionException(
                        message: "Failed offline region timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutOfflineRegionException);
            }
            catch (OperationCanceledException)
            {
                throw;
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
            catch (DbException dbException)
            {
                var failedOfflineRegionDependencyException =
                    new FailedOfflineRegionDependencyException(
                        message: "Failed offline region dependency error occurred, contact support.",
                        innerException: dbException,
                        data: dbException.Data);

                throw await CreateAndLogCriticalDependencyExceptionAsync(failedOfflineRegionDependencyException);
            }
            catch (Exception exception)
            {
                var failedOfflineRegionServiceException =
                    new FailedOfflineRegionServiceException(
                        message: "Failed offline region service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedOfflineRegionServiceException);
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

        private async ValueTask<OfflineRegionDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
            Xeption exception)
        {
            var offlineRegionDependencyException =
                new OfflineRegionDependencyException(
                    message: "Offline region dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogCriticalAsync(offlineRegionDependencyException);

            return offlineRegionDependencyException;
        }

        private async ValueTask<OfflineRegionDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var offlineRegionDependencyException =
                new OfflineRegionDependencyException(
                    message: "Offline region dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(offlineRegionDependencyException);

            return offlineRegionDependencyException;
        }

        private async ValueTask<OfflineRegionServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var offlineRegionServiceException =
                new OfflineRegionServiceException(
                    message: "Offline region service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(offlineRegionServiceException);

            return offlineRegionServiceException;
        }
    }
}
