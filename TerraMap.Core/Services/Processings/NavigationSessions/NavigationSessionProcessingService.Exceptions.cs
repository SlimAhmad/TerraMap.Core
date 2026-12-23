// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Core.Models.Services.Foundations.NavigationSessions.Exceptions;
using TerraMap.Core.Models.Services.Processings.NavigationSessions.Exceptions;
using Xeptions;

namespace TerraMap.Core.Services.Processings.NavigationSessions
{
    internal partial class NavigationSessionProcessingService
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

                var timeoutNavigationSessionProcessingException =
                    new TimeoutNavigationSessionProcessingException(
                        message: "Failed navigation session processing timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutNavigationSessionProcessingException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NavigationSessionValidationException navigationSessionValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    navigationSessionValidationException.InnerException as Xeption);
            }
            catch (NavigationSessionDependencyValidationException navigationSessionDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    navigationSessionDependencyValidationException.InnerException as Xeption);
            }
            catch (NavigationSessionDependencyException navigationSessionDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    navigationSessionDependencyException.InnerException as Xeption);
            }
            catch (NavigationSessionServiceException navigationSessionServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    navigationSessionServiceException.InnerException as Xeption);
            }
            catch (Exception exception)
            {
                var failedNavigationSessionProcessingServiceException =
                    new FailedNavigationSessionProcessingServiceException(
                        message: "Failed navigation session processing service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedNavigationSessionProcessingServiceException);
            }
        }

        private async ValueTask<NavigationSessionProcessingDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var navigationSessionProcessingDependencyValidationException =
                new NavigationSessionProcessingDependencyValidationException(
                    message: "Navigation session processing dependency validation error occurred, fix " +
                        "the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(navigationSessionProcessingDependencyValidationException);

            return navigationSessionProcessingDependencyValidationException;
        }

        private async ValueTask<NavigationSessionProcessingDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var navigationSessionProcessingDependencyException =
                new NavigationSessionProcessingDependencyException(
                    message: "Navigation session processing dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(navigationSessionProcessingDependencyException);

            return navigationSessionProcessingDependencyException;
        }

        private async ValueTask<NavigationSessionProcessingServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var navigationSessionProcessingServiceException =
                new NavigationSessionProcessingServiceException(
                    message: "Navigation session processing service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(navigationSessionProcessingServiceException);

            return navigationSessionProcessingServiceException;
        }
    }
}
