// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Core.Models.Services.Foundations.GeofencePresences.Exceptions;
using Xeptions;

namespace TerraMap.Core.Services.Foundations.GeofencePresences
{
    internal partial class GeofencePresenceService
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

                var timeoutGeofencePresenceException =
                    new TimeoutGeofencePresenceException(
                        message: "Failed geofence presence timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutGeofencePresenceException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullGeofencePresenceException nullGeofencePresenceException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullGeofencePresenceException);
            }
            catch (InvalidGeofencePresenceException invalidGeofencePresenceException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidGeofencePresenceException);
            }
            catch (Exception exception)
            {
                var failedGeofencePresenceServiceException =
                    new FailedGeofencePresenceServiceException(
                        message: "Failed geofence presence service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedGeofencePresenceServiceException);
            }
        }

        private async ValueTask<GeofencePresenceValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var geofencePresenceValidationException =
                new GeofencePresenceValidationException(
                    message: "Geofence presence validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(geofencePresenceValidationException);

            return geofencePresenceValidationException;
        }

        private async ValueTask<GeofencePresenceDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var geofencePresenceDependencyException =
                new GeofencePresenceDependencyException(
                    message: "Geofence presence dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(geofencePresenceDependencyException);

            return geofencePresenceDependencyException;
        }

        private async ValueTask<GeofencePresenceServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var geofencePresenceServiceException =
                new GeofencePresenceServiceException(
                    message: "Geofence presence service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(geofencePresenceServiceException);

            return geofencePresenceServiceException;
        }
    }
}
