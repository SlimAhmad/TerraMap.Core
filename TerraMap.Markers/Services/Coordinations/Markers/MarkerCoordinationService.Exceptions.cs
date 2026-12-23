// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Markers.Models.Services.Coordinations.Markers.Exceptions;
using TerraMap.Markers.Models.Services.Orchestrations.Markers.Exceptions;
using TerraMap.Markers.Models.Services.Orchestrations.Routes.Exceptions;
using Xeptions;

namespace TerraMap.Markers.Services.Coordinations.Markers
{
    internal partial class MarkerCoordinationService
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

                var timeoutMarkerCoordinationException =
                    new TimeoutMarkerCoordinationException(
                        message: "Failed marker coordination timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutMarkerCoordinationException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (MarkerOrchestrationDependencyValidationException markerOrchestrationDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    markerOrchestrationDependencyValidationException.InnerException as Xeption);
            }
            catch (RouteOrchestrationDependencyValidationException routeOrchestrationDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    routeOrchestrationDependencyValidationException.InnerException as Xeption);
            }
            catch (MarkerOrchestrationDependencyException markerOrchestrationDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    markerOrchestrationDependencyException.InnerException as Xeption);
            }
            catch (MarkerOrchestrationServiceException markerOrchestrationServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    markerOrchestrationServiceException.InnerException as Xeption);
            }
            catch (RouteOrchestrationDependencyException routeOrchestrationDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    routeOrchestrationDependencyException.InnerException as Xeption);
            }
            catch (RouteOrchestrationServiceException routeOrchestrationServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    routeOrchestrationServiceException.InnerException as Xeption);
            }
            catch (Exception exception)
            {
                var failedMarkerCoordinationServiceException =
                    new FailedMarkerCoordinationServiceException(
                        message: "Failed marker coordination service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedMarkerCoordinationServiceException);
            }
        }

        private async ValueTask<MarkerCoordinationDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(
                Xeption exception)
        {
            var markerCoordinationDependencyValidationException =
                new MarkerCoordinationDependencyValidationException(
                    message: "Marker coordination dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(markerCoordinationDependencyValidationException);

            return markerCoordinationDependencyValidationException;
        }

        private async ValueTask<MarkerCoordinationDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var markerCoordinationDependencyException =
                new MarkerCoordinationDependencyException(
                    message: "Marker coordination dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(markerCoordinationDependencyException);

            return markerCoordinationDependencyException;
        }

        private async ValueTask<MarkerCoordinationServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var markerCoordinationServiceException =
                new MarkerCoordinationServiceException(
                    message: "Marker coordination service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(markerCoordinationServiceException);

            return markerCoordinationServiceException;
        }
    }
}
