// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Core.Models.Services.Foundations.GeofencePresences.Exceptions;
using TerraMap.Core.Models.Services.Processings.GeofenceAlerts.Exceptions;
using Xeptions;

namespace TerraMap.Core.Services.Processings.GeofenceAlerts
{
    internal partial class GeofenceAlertProcessingService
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

                var timeoutGeofenceAlertProcessingException =
                    new TimeoutGeofenceAlertProcessingException(
                        message: "Failed geofence alert processing timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutGeofenceAlertProcessingException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullGeofenceAlertRequestException nullGeofenceAlertRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullGeofenceAlertRequestException);
            }
            catch (InvalidGeofenceAlertRequestException invalidGeofenceAlertRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidGeofenceAlertRequestException);
            }
            catch (GeofencePresenceValidationException geofencePresenceValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    geofencePresenceValidationException.InnerException as Xeption);
            }
            catch (GeofencePresenceDependencyException geofencePresenceDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    geofencePresenceDependencyException.InnerException as Xeption);
            }
            catch (GeofencePresenceServiceException geofencePresenceServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    geofencePresenceServiceException.InnerException as Xeption);
            }
            catch (Exception exception)
            {
                var failedGeofenceAlertProcessingServiceException =
                    new FailedGeofenceAlertProcessingServiceException(
                        message: "Failed geofence alert processing service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedGeofenceAlertProcessingServiceException);
            }
        }

        private async ValueTask<GeofenceAlertProcessingValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var geofenceAlertProcessingValidationException =
                new GeofenceAlertProcessingValidationException(
                    message: "Geofence alert processing validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(geofenceAlertProcessingValidationException);

            return geofenceAlertProcessingValidationException;
        }

        private async ValueTask<GeofenceAlertProcessingDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var geofenceAlertProcessingDependencyValidationException =
                new GeofenceAlertProcessingDependencyValidationException(
                    message: "Geofence alert processing dependency validation error occurred, " +
                        "fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(geofenceAlertProcessingDependencyValidationException);

            return geofenceAlertProcessingDependencyValidationException;
        }

        private async ValueTask<GeofenceAlertProcessingDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var geofenceAlertProcessingDependencyException =
                new GeofenceAlertProcessingDependencyException(
                    message: "Geofence alert processing dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(geofenceAlertProcessingDependencyException);

            return geofenceAlertProcessingDependencyException;
        }

        private async ValueTask<GeofenceAlertProcessingServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var geofenceAlertProcessingServiceException =
                new GeofenceAlertProcessingServiceException(
                    message: "Geofence alert processing service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(geofenceAlertProcessingServiceException);

            return geofenceAlertProcessingServiceException;
        }
    }
}
