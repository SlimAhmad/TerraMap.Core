// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Core.Models.Services.Coordinations.NavigationSessions.Exceptions;
using TerraMap.Core.Models.Services.Orchestrations.NavigationSessions.Exceptions;
using TerraMap.Core.Models.Services.Orchestrations.Places.Exceptions;
using Xeptions;

namespace TerraMap.Core.Services.Coordinations.NavigationSessions
{
    internal partial class NavigationCoordinationService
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

                var timeoutNavigationCoordinationException =
                    new TimeoutNavigationCoordinationException(
                        message: "Failed navigation coordination timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutNavigationCoordinationException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullNavigationCoordinationException nullNavigationCoordinationException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullNavigationCoordinationException);
            }
            catch (NotFoundNavigationCoordinationException notFoundNavigationCoordinationException)
            {
                throw await CreateAndLogValidationExceptionAsync(notFoundNavigationCoordinationException);
            }
            catch (NavigationOrchestrationValidationException navigationOrchestrationValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    navigationOrchestrationValidationException.InnerException as Xeption);
            }
            catch (NavigationOrchestrationDependencyValidationException
                navigationOrchestrationDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    navigationOrchestrationDependencyValidationException.InnerException as Xeption);
            }
            catch (PlaceOrchestrationDependencyValidationException placeOrchestrationDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    placeOrchestrationDependencyValidationException.InnerException as Xeption);
            }
            catch (NavigationOrchestrationDependencyException navigationOrchestrationDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    navigationOrchestrationDependencyException.InnerException as Xeption);
            }
            catch (NavigationOrchestrationServiceException navigationOrchestrationServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    navigationOrchestrationServiceException.InnerException as Xeption);
            }
            catch (PlaceOrchestrationDependencyException placeOrchestrationDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    placeOrchestrationDependencyException.InnerException as Xeption);
            }
            catch (PlaceOrchestrationServiceException placeOrchestrationServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    placeOrchestrationServiceException.InnerException as Xeption);
            }
            catch (Exception exception)
            {
                var failedNavigationCoordinationServiceException =
                    new FailedNavigationCoordinationServiceException(
                        message: "Failed navigation coordination service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedNavigationCoordinationServiceException);
            }
        }

        private async ValueTask<NavigationCoordinationValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var navigationCoordinationValidationException =
                new NavigationCoordinationValidationException(
                    message: "Navigation coordination validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(navigationCoordinationValidationException);

            return navigationCoordinationValidationException;
        }

        private async ValueTask<NavigationCoordinationDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var navigationCoordinationDependencyValidationException =
                new NavigationCoordinationDependencyValidationException(
                    message: "Navigation coordination dependency validation error occurred, fix the " +
                        "errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(navigationCoordinationDependencyValidationException);

            return navigationCoordinationDependencyValidationException;
        }

        private async ValueTask<NavigationCoordinationDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var navigationCoordinationDependencyException =
                new NavigationCoordinationDependencyException(
                    message: "Navigation coordination dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(navigationCoordinationDependencyException);

            return navigationCoordinationDependencyException;
        }

        private async ValueTask<NavigationCoordinationServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var navigationCoordinationServiceException =
                new NavigationCoordinationServiceException(
                    message: "Navigation coordination service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(navigationCoordinationServiceException);

            return navigationCoordinationServiceException;
        }
    }
}
