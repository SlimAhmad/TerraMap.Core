// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Renderers.Exceptions;
using TerraMap.Markers.Models.Services.Foundations.MarkerCameras.Exceptions;
using Xeptions;

namespace TerraMap.Markers.Services.Foundations.MarkerCameras
{
    internal partial class MarkerCameraService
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

                var timeoutMarkerCameraException =
                    new TimeoutMarkerCameraException(
                        message: "Failed marker camera timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutMarkerCameraException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullMarkerCameraException nullMarkerCameraException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullMarkerCameraException);
            }
            catch (InvalidMarkerCameraException invalidMarkerCameraException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidMarkerCameraException);
            }
            catch (Exception exception)
                when (exception is IMapRendererValidationException)
            {
                var invalidMarkerCameraDependencyException =
                    new InvalidMarkerCameraDependencyException(
                        message: "The map refused the camera, fix the errors and try again.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(invalidMarkerCameraDependencyException);
            }
            catch (Exception exception)
                when (exception is IMapRendererDependencyException or IMapRendererServiceException)
            {
                var failedMarkerCameraDependencyException =
                    new FailedMarkerCameraDependencyException(
                        message: "Failed marker camera dependency error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogDependencyExceptionAsync(failedMarkerCameraDependencyException);
            }
            catch (Exception exception)
            {
                var failedMarkerCameraServiceException =
                    new FailedMarkerCameraServiceException(
                        message: "Failed marker camera service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedMarkerCameraServiceException);
            }
        }

        private async ValueTask<MarkerCameraValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var markerCameraValidationException =
                new MarkerCameraValidationException(
                    message: "Marker camera validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(markerCameraValidationException);

            return markerCameraValidationException;
        }

        private async ValueTask<MarkerCameraDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(
                Xeption exception)
        {
            var markerCameraDependencyValidationException =
                new MarkerCameraDependencyValidationException(
                    message: "Marker camera dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(markerCameraDependencyValidationException);

            return markerCameraDependencyValidationException;
        }

        private async ValueTask<MarkerCameraDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var markerCameraDependencyException =
                new MarkerCameraDependencyException(
                    message: "Marker camera dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(markerCameraDependencyException);

            return markerCameraDependencyException;
        }

        private async ValueTask<MarkerCameraServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var markerCameraServiceException =
                new MarkerCameraServiceException(
                    message: "Marker camera service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(markerCameraServiceException);

            return markerCameraServiceException;
        }
    }
}
