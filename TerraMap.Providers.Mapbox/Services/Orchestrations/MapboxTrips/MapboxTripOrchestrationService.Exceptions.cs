// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxTrips.Exceptions;
using TerraMap.Providers.Mapbox.Models.Services.Orchestrations.MapboxTrips.Exceptions;
using Xeptions;

namespace TerraMap.Providers.Mapbox.Services.Orchestrations.MapboxTrips
{
    internal partial class MapboxTripOrchestrationService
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

                var timeoutMapboxTripOrchestrationException =
                    new TimeoutMapboxTripOrchestrationException(
                        message: "Failed Mapbox trip orchestration timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutMapboxTripOrchestrationException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (MapboxTripValidationException mapboxTripValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    mapboxTripValidationException.InnerException as Xeption);
            }
            catch (MapboxTripDependencyValidationException mapboxTripDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    mapboxTripDependencyValidationException.InnerException as Xeption);
            }
            catch (MapboxTripDependencyException mapboxTripDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    mapboxTripDependencyException.InnerException as Xeption);
            }
            catch (MapboxTripServiceException mapboxTripServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    mapboxTripServiceException.InnerException as Xeption);
            }
            catch (Exception exception)
            {
                var failedMapboxTripOrchestrationServiceException =
                    new FailedMapboxTripOrchestrationServiceException(
                        message: "Failed Mapbox trip orchestration service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedMapboxTripOrchestrationServiceException);
            }
        }

        private async ValueTask<MapboxTripOrchestrationDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var mapboxTripOrchestrationDependencyValidationException =
                new MapboxTripOrchestrationDependencyValidationException(
                    message: "Mapbox trip orchestration dependency validation error occurred, fix the " +
                        "errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxTripOrchestrationDependencyValidationException);

            return mapboxTripOrchestrationDependencyValidationException;
        }

        private async ValueTask<MapboxTripOrchestrationDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var mapboxTripOrchestrationDependencyException =
                new MapboxTripOrchestrationDependencyException(
                    message: "Mapbox trip orchestration dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxTripOrchestrationDependencyException);

            return mapboxTripOrchestrationDependencyException;
        }

        private async ValueTask<MapboxTripOrchestrationServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var mapboxTripOrchestrationServiceException =
                new MapboxTripOrchestrationServiceException(
                    message: "Mapbox trip orchestration service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxTripOrchestrationServiceException);

            return mapboxTripOrchestrationServiceException;
        }
    }
}
