// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Navigation.Models.Services.Foundations.Trips.Exceptions;
using Xeptions;

namespace TerraMap.Navigation.Services.Foundations.Trips
{
    internal partial class TripService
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

                var timeoutTripException =
                    new TimeoutTripException(
                        message: "Failed trip timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutTripException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullTripException nullTripException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullTripException);
            }
            catch (InvalidTripException invalidTripException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidTripException);
            }
            catch (NotFoundTripException notFoundTripException)
            {
                throw await CreateAndLogValidationExceptionAsync(notFoundTripException);
            }
            catch (Exception exception)
            {
                var failedTripServiceException =
                    new FailedTripServiceException(
                        message: "Failed trip service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedTripServiceException);
            }
        }

        private async ValueTask<TripValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var tripValidationException =
                new TripValidationException(
                    message: "Trip validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(tripValidationException);

            return tripValidationException;
        }

        private async ValueTask<TripDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var tripDependencyException =
                new TripDependencyException(
                    message: "Trip dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(tripDependencyException);

            return tripDependencyException;
        }

        private async ValueTask<TripServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var tripServiceException =
                new TripServiceException(
                    message: "Trip service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(tripServiceException);

            return tripServiceException;
        }
    }
}
