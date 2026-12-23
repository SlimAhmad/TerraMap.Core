// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Core.Models.Services.Orchestrations.NavigationSessions.Exceptions;
using TerraMap.Core.Models.Services.Processings.Locations.Exceptions;
using TerraMap.Core.Models.Services.Processings.NavigationSessions.Exceptions;
using TerraMap.Core.Models.Services.Processings.Routes.Exceptions;
using Xeptions;

namespace TerraMap.Core.Services.Orchestrations.NavigationSessions
{
    internal partial class NavigationOrchestrationService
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

                var timeoutNavigationOrchestrationException =
                    new TimeoutNavigationOrchestrationException(
                        message: "Failed navigation orchestration timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutNavigationOrchestrationException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullNavigationOrchestrationException nullNavigationOrchestrationException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullNavigationOrchestrationException);
            }
            catch (LocationProcessingDependencyValidationException locationProcessingDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    locationProcessingDependencyValidationException.InnerException as Xeption);
            }
            catch (NavigationSessionProcessingDependencyValidationException
                navigationSessionProcessingDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    navigationSessionProcessingDependencyValidationException.InnerException as Xeption);
            }
            catch (RouteProcessingDependencyValidationException routeProcessingDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    routeProcessingDependencyValidationException.InnerException as Xeption);
            }
            catch (LocationProcessingDependencyException locationProcessingDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    locationProcessingDependencyException.InnerException as Xeption);
            }
            catch (LocationProcessingServiceException locationProcessingServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    locationProcessingServiceException.InnerException as Xeption);
            }
            catch (NavigationSessionProcessingDependencyException navigationSessionProcessingDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    navigationSessionProcessingDependencyException.InnerException as Xeption);
            }
            catch (NavigationSessionProcessingServiceException navigationSessionProcessingServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    navigationSessionProcessingServiceException.InnerException as Xeption);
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
            catch (Exception exception)
            {
                var failedNavigationOrchestrationServiceException =
                    new FailedNavigationOrchestrationServiceException(
                        message: "Failed navigation orchestration service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedNavigationOrchestrationServiceException);
            }
        }

        private async ValueTask<NavigationOrchestrationValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var navigationOrchestrationValidationException =
                new NavigationOrchestrationValidationException(
                    message: "Navigation orchestration validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(navigationOrchestrationValidationException);

            return navigationOrchestrationValidationException;
        }

        private async ValueTask<NavigationOrchestrationDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var navigationOrchestrationDependencyValidationException =
                new NavigationOrchestrationDependencyValidationException(
                    message: "Navigation orchestration dependency validation error occurred, fix the " +
                        "errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(navigationOrchestrationDependencyValidationException);

            return navigationOrchestrationDependencyValidationException;
        }

        private async ValueTask<NavigationOrchestrationDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var navigationOrchestrationDependencyException =
                new NavigationOrchestrationDependencyException(
                    message: "Navigation orchestration dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(navigationOrchestrationDependencyException);

            return navigationOrchestrationDependencyException;
        }

        private async ValueTask<NavigationOrchestrationServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var navigationOrchestrationServiceException =
                new NavigationOrchestrationServiceException(
                    message: "Navigation orchestration service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(navigationOrchestrationServiceException);

            return navigationOrchestrationServiceException;
        }
    }
}
