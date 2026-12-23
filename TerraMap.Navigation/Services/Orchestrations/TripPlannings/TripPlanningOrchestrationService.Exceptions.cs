// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Navigation.Models.Services.Orchestrations.TripPlannings.Exceptions;
using TerraMap.Navigation.Models.Services.Processings.Routes.Exceptions;
using TerraMap.Navigation.Models.Services.Processings.Trips.Exceptions;
using Xeptions;

namespace TerraMap.Navigation.Services.Orchestrations.TripPlannings
{
    internal partial class TripPlanningOrchestrationService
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

                var timeoutTripPlanningOrchestrationException =
                    new TimeoutTripPlanningOrchestrationException(
                        message: "Failed trip planning orchestration timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutTripPlanningOrchestrationException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (RouteProcessingDependencyValidationException routeProcessingDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    routeProcessingDependencyValidationException.InnerException as Xeption);
            }
            catch (TripProcessingValidationException tripProcessingValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    tripProcessingValidationException.InnerException as Xeption);
            }
            catch (TripProcessingDependencyValidationException tripProcessingDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    tripProcessingDependencyValidationException.InnerException as Xeption);
            }
            catch (RouteProcessingDependencyException routeProcessingDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    routeProcessingDependencyException.InnerException as Xeption);
            }
            catch (RouteProcessingServiceException routeProcessingServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    routeProcessingServiceException.InnerException as Xeption);
            }
            catch (TripProcessingDependencyException tripProcessingDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    tripProcessingDependencyException.InnerException as Xeption);
            }
            catch (TripProcessingServiceException tripProcessingServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    tripProcessingServiceException.InnerException as Xeption);
            }
            catch (Exception exception)
            {
                var failedTripPlanningOrchestrationServiceException =
                    new FailedTripPlanningOrchestrationServiceException(
                        message: "Failed trip planning orchestration service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedTripPlanningOrchestrationServiceException);
            }
        }

        private async ValueTask<TripPlanningOrchestrationDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var tripPlanningOrchestrationDependencyValidationException =
                new TripPlanningOrchestrationDependencyValidationException(
                    message: "Trip planning orchestration dependency validation error occurred, fix the " +
                        "errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(tripPlanningOrchestrationDependencyValidationException);

            return tripPlanningOrchestrationDependencyValidationException;
        }

        private async ValueTask<TripPlanningOrchestrationDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var tripPlanningOrchestrationDependencyException =
                new TripPlanningOrchestrationDependencyException(
                    message: "Trip planning orchestration dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(tripPlanningOrchestrationDependencyException);

            return tripPlanningOrchestrationDependencyException;
        }

        private async ValueTask<TripPlanningOrchestrationServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var tripPlanningOrchestrationServiceException =
                new TripPlanningOrchestrationServiceException(
                    message: "Trip planning orchestration service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(tripPlanningOrchestrationServiceException);

            return tripPlanningOrchestrationServiceException;
        }
    }
}
