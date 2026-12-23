// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Renderers.Exceptions;
using TerraMap.Markers.Models.Services.Foundations.MarkerLayers.Exceptions;
using Xeptions;

namespace TerraMap.Markers.Services.Foundations.MarkerLayers
{
    internal partial class MarkerLayerService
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

                var timeoutMarkerLayerException =
                    new TimeoutMarkerLayerException(
                        message: "Failed marker layer timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutMarkerLayerException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullMarkerLayerException nullMarkerLayerException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullMarkerLayerException);
            }
            catch (Exception exception)
                when (exception is IMapRendererValidationException)
            {
                var invalidMarkerLayerDependencyException =
                    new InvalidMarkerLayerDependencyException(
                        message: "The map refused the markers, fix the errors and try again.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(invalidMarkerLayerDependencyException);
            }
            catch (Exception exception)
                when (exception is IMapRendererDependencyException or IMapRendererServiceException)
            {
                var failedMarkerLayerDependencyException =
                    new FailedMarkerLayerDependencyException(
                        message: "Failed marker layer dependency error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogDependencyExceptionAsync(failedMarkerLayerDependencyException);
            }
            catch (Exception exception)
            {
                var failedMarkerLayerServiceException =
                    new FailedMarkerLayerServiceException(
                        message: "Failed marker layer service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedMarkerLayerServiceException);
            }
        }

        private async ValueTask<MarkerLayerValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var markerLayerValidationException =
                new MarkerLayerValidationException(
                    message: "Marker layer validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(markerLayerValidationException);

            return markerLayerValidationException;
        }

        private async ValueTask<MarkerLayerDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(
                Xeption exception)
        {
            var markerLayerDependencyValidationException =
                new MarkerLayerDependencyValidationException(
                    message: "Marker layer dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(markerLayerDependencyValidationException);

            return markerLayerDependencyValidationException;
        }

        private async ValueTask<MarkerLayerDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var markerLayerDependencyException =
                new MarkerLayerDependencyException(
                    message: "Marker layer dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(markerLayerDependencyException);

            return markerLayerDependencyException;
        }

        private async ValueTask<MarkerLayerServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var markerLayerServiceException =
                new MarkerLayerServiceException(
                    message: "Marker layer service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(markerLayerServiceException);

            return markerLayerServiceException;
        }
    }
}
