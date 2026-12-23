// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Navigation.Models.Services.Foundations.Trips.Exceptions;
using TerraMap.Navigation.Models.Services.Processings.Trips.Exceptions;
using Xeptions;

namespace TerraMap.Navigation.Services.Processings.Trips
{
    internal partial class TripProcessingService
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

                var timeoutTripProcessingException =
                    new TimeoutTripProcessingException(
                        message: "Failed trip processing timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutTripProcessingException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (InvalidTripProcessingException invalidTripProcessingException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidTripProcessingException);
            }
            catch (TripValidationException tripValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    tripValidationException.InnerException as Xeption);
            }
            catch (TripDependencyException tripDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    tripDependencyException.InnerException as Xeption);
            }
            catch (TripServiceException tripServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    tripServiceException.InnerException as Xeption);
            }
            catch (Exception exception)
            {
                var failedTripProcessingServiceException =
                    new FailedTripProcessingServiceException(
                        message: "Failed trip processing service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedTripProcessingServiceException);
            }
        }

        private async ValueTask<TripProcessingValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var tripProcessingValidationException =
                new TripProcessingValidationException(
                    message: "Trip processing validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(tripProcessingValidationException);

            return tripProcessingValidationException;
        }

        private async ValueTask<TripProcessingDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var tripProcessingDependencyValidationException =
                new TripProcessingDependencyValidationException(
                    message: "Trip processing dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(tripProcessingDependencyValidationException);

            return tripProcessingDependencyValidationException;
        }

        private async ValueTask<TripProcessingDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var tripProcessingDependencyException =
                new TripProcessingDependencyException(
                    message: "Trip processing dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(tripProcessingDependencyException);

            return tripProcessingDependencyException;
        }

        private async ValueTask<TripProcessingServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var tripProcessingServiceException =
                new TripProcessingServiceException(
                    message: "Trip processing service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(tripProcessingServiceException);

            return tripProcessingServiceException;
        }
    }
}
