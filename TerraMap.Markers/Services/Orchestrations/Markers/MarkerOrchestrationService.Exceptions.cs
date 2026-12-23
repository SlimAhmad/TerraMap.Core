// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Markers.Models.Services.Foundations.MarkerCameras.Exceptions;
using TerraMap.Markers.Models.Services.Foundations.MarkerLayers.Exceptions;
using TerraMap.Markers.Models.Services.Foundations.MarkerMovements.Exceptions;
using TerraMap.Markers.Models.Services.Orchestrations.Markers.Exceptions;
using Xeptions;

namespace TerraMap.Markers.Services.Orchestrations.Markers
{
    internal partial class MarkerOrchestrationService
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

                var timeoutMarkerOrchestrationException =
                    new TimeoutMarkerOrchestrationException(
                        message: "Failed marker orchestration timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutMarkerOrchestrationException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (MarkerMovementValidationException markerMovementValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    markerMovementValidationException.InnerException as Xeption);
            }
            catch (MarkerLayerValidationException markerLayerValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    markerLayerValidationException.InnerException as Xeption);
            }
            catch (MarkerLayerDependencyValidationException markerLayerDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    markerLayerDependencyValidationException.InnerException as Xeption);
            }
            catch (MarkerCameraValidationException markerCameraValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    markerCameraValidationException.InnerException as Xeption);
            }
            catch (MarkerCameraDependencyValidationException markerCameraDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    markerCameraDependencyValidationException.InnerException as Xeption);
            }
            catch (MarkerMovementDependencyException markerMovementDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    markerMovementDependencyException.InnerException as Xeption);
            }
            catch (MarkerMovementServiceException markerMovementServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    markerMovementServiceException.InnerException as Xeption);
            }
            catch (MarkerLayerDependencyException markerLayerDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    markerLayerDependencyException.InnerException as Xeption);
            }
            catch (MarkerLayerServiceException markerLayerServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    markerLayerServiceException.InnerException as Xeption);
            }
            catch (MarkerCameraDependencyException markerCameraDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    markerCameraDependencyException.InnerException as Xeption);
            }
            catch (MarkerCameraServiceException markerCameraServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    markerCameraServiceException.InnerException as Xeption);
            }
            catch (Exception exception)
            {
                var failedMarkerOrchestrationServiceException =
                    new FailedMarkerOrchestrationServiceException(
                        message: "Failed marker orchestration service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedMarkerOrchestrationServiceException);
            }
        }

        private async ValueTask<MarkerOrchestrationDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(
                Xeption exception)
        {
            var markerOrchestrationDependencyValidationException =
                new MarkerOrchestrationDependencyValidationException(
                    message: "Marker orchestration dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(markerOrchestrationDependencyValidationException);

            return markerOrchestrationDependencyValidationException;
        }

        private async ValueTask<MarkerOrchestrationDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var markerOrchestrationDependencyException =
                new MarkerOrchestrationDependencyException(
                    message: "Marker orchestration dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(markerOrchestrationDependencyException);

            return markerOrchestrationDependencyException;
        }

        private async ValueTask<MarkerOrchestrationServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var markerOrchestrationServiceException =
                new MarkerOrchestrationServiceException(
                    message: "Marker orchestration service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(markerOrchestrationServiceException);

            return markerOrchestrationServiceException;
        }
    }
}
