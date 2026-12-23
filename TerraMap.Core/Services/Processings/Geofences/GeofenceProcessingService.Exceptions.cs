// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Core.Models.Services.Foundations.Locations.Exceptions;
using TerraMap.Core.Models.Services.Processings.Geofences.Exceptions;
using Xeptions;

namespace TerraMap.Core.Services.Processings.Geofences
{
    internal partial class GeofenceProcessingService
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

                var timeoutGeofenceProcessingException =
                    new TimeoutGeofenceProcessingException(
                        message: "Failed geofence processing timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutGeofenceProcessingException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (InvalidGeofenceException invalidGeofenceException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidGeofenceException);
            }
            catch (LocationValidationException locationValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    locationValidationException.InnerException as Xeption);
            }
            catch (LocationDependencyValidationException locationDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    locationDependencyValidationException.InnerException as Xeption);
            }
            catch (LocationDependencyException locationDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    locationDependencyException.InnerException as Xeption);
            }
            catch (LocationServiceException locationServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    locationServiceException.InnerException as Xeption);
            }
            catch (Exception exception)
            {
                var failedGeofenceProcessingServiceException =
                    new FailedGeofenceProcessingServiceException(
                        message: "Failed geofence processing service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedGeofenceProcessingServiceException);
            }
        }

        private async ValueTask<GeofenceProcessingValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var geofenceProcessingValidationException =
                new GeofenceProcessingValidationException(
                    message: "Geofence processing validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(geofenceProcessingValidationException);

            return geofenceProcessingValidationException;
        }

        private async ValueTask<GeofenceProcessingDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var geofenceProcessingDependencyValidationException =
                new GeofenceProcessingDependencyValidationException(
                    message: "Geofence processing dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(geofenceProcessingDependencyValidationException);

            return geofenceProcessingDependencyValidationException;
        }

        private async ValueTask<GeofenceProcessingDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var geofenceProcessingDependencyException =
                new GeofenceProcessingDependencyException(
                    message: "Geofence processing dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(geofenceProcessingDependencyException);

            return geofenceProcessingDependencyException;
        }

        private async ValueTask<GeofenceProcessingServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var geofenceProcessingServiceException =
                new GeofenceProcessingServiceException(
                    message: "Geofence processing service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(geofenceProcessingServiceException);

            return geofenceProcessingServiceException;
        }
    }
}
