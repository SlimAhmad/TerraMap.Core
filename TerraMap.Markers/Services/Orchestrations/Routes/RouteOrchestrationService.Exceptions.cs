// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Markers.Models.Services.Foundations.RouteLayers.Exceptions;
using TerraMap.Markers.Models.Services.Foundations.RouteProgresses.Exceptions;
using TerraMap.Markers.Models.Services.Orchestrations.Routes.Exceptions;
using Xeptions;

namespace TerraMap.Markers.Services.Orchestrations.Routes
{
    internal partial class RouteOrchestrationService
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

                var timeoutRouteOrchestrationException =
                    new TimeoutRouteOrchestrationException(
                        message: "Failed route orchestration timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutRouteOrchestrationException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (RouteProgressValidationException routeProgressValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    routeProgressValidationException.InnerException as Xeption);
            }
            catch (RouteLayerValidationException routeLayerValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    routeLayerValidationException.InnerException as Xeption);
            }
            catch (RouteLayerDependencyValidationException routeLayerDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    routeLayerDependencyValidationException.InnerException as Xeption);
            }
            catch (RouteProgressDependencyException routeProgressDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    routeProgressDependencyException.InnerException as Xeption);
            }
            catch (RouteProgressServiceException routeProgressServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    routeProgressServiceException.InnerException as Xeption);
            }
            catch (RouteLayerDependencyException routeLayerDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    routeLayerDependencyException.InnerException as Xeption);
            }
            catch (RouteLayerServiceException routeLayerServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    routeLayerServiceException.InnerException as Xeption);
            }
            catch (Exception exception)
            {
                var failedRouteOrchestrationServiceException =
                    new FailedRouteOrchestrationServiceException(
                        message: "Failed route orchestration service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedRouteOrchestrationServiceException);
            }
        }

        private async ValueTask<RouteOrchestrationDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(
                Xeption exception)
        {
            var routeOrchestrationDependencyValidationException =
                new RouteOrchestrationDependencyValidationException(
                    message: "Route orchestration dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(routeOrchestrationDependencyValidationException);

            return routeOrchestrationDependencyValidationException;
        }

        private async ValueTask<RouteOrchestrationDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var routeOrchestrationDependencyException =
                new RouteOrchestrationDependencyException(
                    message: "Route orchestration dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(routeOrchestrationDependencyException);

            return routeOrchestrationDependencyException;
        }

        private async ValueTask<RouteOrchestrationServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var routeOrchestrationServiceException =
                new RouteOrchestrationServiceException(
                    message: "Route orchestration service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(routeOrchestrationServiceException);

            return routeOrchestrationServiceException;
        }
    }
}
