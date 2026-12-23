// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Markers.Models.Services.Foundations.MarkerMovements.Exceptions;
using Xeptions;

namespace TerraMap.Markers.Services.Foundations.MarkerMovements
{
    internal partial class MarkerMovementService
    {
        private delegate ValueTask ReturningNothingFunction();
        private delegate ValueTask<T> ReturningFunction<T>();

        private async ValueTask TryCatch(
            ReturningNothingFunction returningNothingFunction,
            CancellationToken cancellationToken)
        {
            await TryCatch(
                async () =>
                {
                    await returningNothingFunction();

                    return true;
                },
                cancellationToken);
        }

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

                var timeoutMarkerMovementException =
                    new TimeoutMarkerMovementException(
                        message: "Failed marker movement timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutMarkerMovementException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullMarkerMovementException nullMarkerMovementException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullMarkerMovementException);
            }
            catch (InvalidMarkerMovementException invalidMarkerMovementException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidMarkerMovementException);
            }
            catch (Exception exception)
            {
                var failedMarkerMovementServiceException =
                    new FailedMarkerMovementServiceException(
                        message: "Failed marker movement service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedMarkerMovementServiceException);
            }
        }

        private async ValueTask<MarkerMovementValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var markerMovementValidationException =
                new MarkerMovementValidationException(
                    message: "Marker movement validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(markerMovementValidationException);

            return markerMovementValidationException;
        }

        private async ValueTask<MarkerMovementDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var markerMovementDependencyException =
                new MarkerMovementDependencyException(
                    message: "Marker movement dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(markerMovementDependencyException);

            return markerMovementDependencyException;
        }

        private async ValueTask<MarkerMovementServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var markerMovementServiceException =
                new MarkerMovementServiceException(
                    message: "Marker movement service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(markerMovementServiceException);

            return markerMovementServiceException;
        }
    }
}
