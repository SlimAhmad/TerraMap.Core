// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Providers.LocationFeed.Models.Services.Foundations.LocationFeeds.Exceptions;
using Xeptions;

namespace TerraMap.Providers.LocationFeed.Services.Foundations.LocationFeeds
{
    internal partial class LocationFeedService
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

                var timeoutLocationFeedException =
                    new TimeoutLocationFeedException(
                        message: "Failed location feed timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutLocationFeedException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullLocationFeedException nullLocationFeedException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullLocationFeedException);
            }
            catch (InvalidLocationFeedException invalidLocationFeedException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidLocationFeedException);
            }
            catch (NullLocationFeedRequestException nullLocationFeedRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullLocationFeedRequestException);
            }
            catch (Exception exception)
            {
                var failedLocationFeedServiceException =
                    new FailedLocationFeedServiceException(
                        message: "Failed location feed service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedLocationFeedServiceException);
            }
        }

        private async ValueTask<LocationFeedValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var locationFeedValidationException =
                new LocationFeedValidationException(
                    message: "Location feed validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(locationFeedValidationException);

            return locationFeedValidationException;
        }

        private async ValueTask<LocationFeedDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var locationFeedDependencyException =
                new LocationFeedDependencyException(
                    message: "Location feed dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(locationFeedDependencyException);

            return locationFeedDependencyException;
        }

        private async ValueTask<LocationFeedServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var locationFeedServiceException =
                new LocationFeedServiceException(
                    message: "Location feed service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(locationFeedServiceException);

            return locationFeedServiceException;
        }
    }
}
