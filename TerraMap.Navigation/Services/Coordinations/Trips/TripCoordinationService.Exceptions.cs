// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Navigation.Models.Services.Coordinations.Trips.Exceptions;
using TerraMap.Navigation.Models.Services.Orchestrations.TripGuidances.Exceptions;
using TerraMap.Navigation.Models.Services.Orchestrations.TripPlannings.Exceptions;
using Xeptions;

namespace TerraMap.Navigation.Services.Coordinations.Trips
{
    internal partial class TripCoordinationService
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

                var timeoutTripCoordinationException =
                    new TimeoutTripCoordinationException(
                        message: "Failed trip coordination timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutTripCoordinationException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (TripGuidanceOrchestrationDependencyValidationException
                tripGuidanceOrchestrationDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    tripGuidanceOrchestrationDependencyValidationException.InnerException as Xeption);
            }
            catch (TripPlanningOrchestrationDependencyValidationException
                tripPlanningOrchestrationDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    tripPlanningOrchestrationDependencyValidationException.InnerException as Xeption);
            }
            catch (TripGuidanceOrchestrationDependencyException tripGuidanceOrchestrationDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    tripGuidanceOrchestrationDependencyException.InnerException as Xeption);
            }
            catch (TripGuidanceOrchestrationServiceException tripGuidanceOrchestrationServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    tripGuidanceOrchestrationServiceException.InnerException as Xeption);
            }
            catch (TripPlanningOrchestrationDependencyException tripPlanningOrchestrationDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    tripPlanningOrchestrationDependencyException.InnerException as Xeption);
            }
            catch (TripPlanningOrchestrationServiceException tripPlanningOrchestrationServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    tripPlanningOrchestrationServiceException.InnerException as Xeption);
            }
            catch (Exception exception)
            {
                var failedTripCoordinationServiceException =
                    new FailedTripCoordinationServiceException(
                        message: "Failed trip coordination service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedTripCoordinationServiceException);
            }
        }

        private async ValueTask<TripCoordinationDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var tripCoordinationDependencyValidationException =
                new TripCoordinationDependencyValidationException(
                    message: "Trip coordination dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(tripCoordinationDependencyValidationException);

            return tripCoordinationDependencyValidationException;
        }

        private async ValueTask<TripCoordinationDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var tripCoordinationDependencyException =
                new TripCoordinationDependencyException(
                    message: "Trip coordination dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(tripCoordinationDependencyException);

            return tripCoordinationDependencyException;
        }

        private async ValueTask<TripCoordinationServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var tripCoordinationServiceException =
                new TripCoordinationServiceException(
                    message: "Trip coordination service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(tripCoordinationServiceException);

            return tripCoordinationServiceException;
        }
    }
}
