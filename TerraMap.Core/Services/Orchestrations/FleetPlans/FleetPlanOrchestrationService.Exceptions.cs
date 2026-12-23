// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Core.Models.Services.Foundations.FleetPlans.Exceptions;
using TerraMap.Core.Models.Services.Foundations.RouteMatrices.Exceptions;
using TerraMap.Core.Models.Services.Foundations.Routes.Exceptions;
using TerraMap.Core.Models.Services.Orchestrations.FleetPlans.Exceptions;
using Xeptions;

namespace TerraMap.Core.Services.Orchestrations.FleetPlans
{
    internal partial class FleetPlanOrchestrationService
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

                var timeoutFleetPlanOrchestrationException =
                    new TimeoutFleetPlanOrchestrationException(
                        message: "Failed fleet plan orchestration timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutFleetPlanOrchestrationException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (FleetPlanValidationException fleetPlanValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    fleetPlanValidationException.InnerException as Xeption);
            }
            catch (RouteMatrixValidationException routeMatrixValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    routeMatrixValidationException.InnerException as Xeption);
            }
            catch (RouteValidationException routeValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    routeValidationException.InnerException as Xeption);
            }
            catch (FleetPlanDependencyValidationException fleetPlanDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    fleetPlanDependencyValidationException.InnerException as Xeption);
            }
            catch (RouteMatrixDependencyValidationException routeMatrixDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    routeMatrixDependencyValidationException.InnerException as Xeption);
            }
            catch (RouteDependencyValidationException routeDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    routeDependencyValidationException.InnerException as Xeption);
            }
            catch (FleetPlanDependencyException fleetPlanDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    fleetPlanDependencyException.InnerException as Xeption);
            }
            catch (RouteMatrixDependencyException routeMatrixDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    routeMatrixDependencyException.InnerException as Xeption);
            }
            catch (RouteDependencyException routeDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    routeDependencyException.InnerException as Xeption);
            }
            catch (FleetPlanServiceException fleetPlanServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    fleetPlanServiceException.InnerException as Xeption);
            }
            catch (RouteMatrixServiceException routeMatrixServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    routeMatrixServiceException.InnerException as Xeption);
            }
            catch (RouteServiceException routeServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    routeServiceException.InnerException as Xeption);
            }
            catch (Exception exception)
            {
                var failedFleetPlanOrchestrationServiceException =
                    new FailedFleetPlanOrchestrationServiceException(
                        message: "Failed fleet plan orchestration service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedFleetPlanOrchestrationServiceException);
            }
        }

        private async ValueTask<FleetPlanOrchestrationDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var fleetPlanOrchestrationDependencyValidationException =
                new FleetPlanOrchestrationDependencyValidationException(
                    message: "Fleet plan orchestration dependency validation error occurred, " +
                        "fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(fleetPlanOrchestrationDependencyValidationException);

            return fleetPlanOrchestrationDependencyValidationException;
        }

        private async ValueTask<FleetPlanOrchestrationDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var fleetPlanOrchestrationDependencyException =
                new FleetPlanOrchestrationDependencyException(
                    message: "Fleet plan orchestration dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(fleetPlanOrchestrationDependencyException);

            return fleetPlanOrchestrationDependencyException;
        }

        private async ValueTask<FleetPlanOrchestrationServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var fleetPlanOrchestrationServiceException =
                new FleetPlanOrchestrationServiceException(
                    message: "Fleet plan orchestration service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(fleetPlanOrchestrationServiceException);

            return fleetPlanOrchestrationServiceException;
        }
    }
}
