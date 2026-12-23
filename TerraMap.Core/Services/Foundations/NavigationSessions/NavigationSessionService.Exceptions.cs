// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;

using System.Threading.Tasks;
using TerraMap.Abstractions.NavigationSessions.Exceptions;
using TerraMap.Core.Models.Services.Foundations.NavigationSessions.Exceptions;
using Xeptions;

namespace TerraMap.Core.Services.Foundations.NavigationSessions
{
    internal partial class NavigationSessionService
    {
        private delegate ValueTask<T> ReturningFunction<T>();

        private async ValueTask<T> TryCatch<T>(ReturningFunction<T> returningFunction)
        {
            try
            {
                return await returningFunction();
            }
            catch (NullNavigationSessionException nullNavigationSessionException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullNavigationSessionException);
            }
            catch (InvalidNavigationSessionException invalidNavigationSessionException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidNavigationSessionException);
            }
            catch (NotSupportedException notSupportedException)
            {
                var notSupportedNavigationSessionException =
                    new NotSupportedNavigationSessionException(
                        message: "Navigation is not supported, no navigation provider is registered.",
                        innerException: notSupportedException,
                        data: notSupportedException.Data);

                throw await CreateAndLogValidationExceptionAsync(notSupportedNavigationSessionException);
            }
            catch (Exception exception)
                when (exception is INavigationProviderValidationException)
            {
                var rejectedNavigationSessionException =
                    new RejectedNavigationSessionException(
                        message: "Navigation request was rejected by the provider, fix the errors and try again.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(rejectedNavigationSessionException);
            }
            catch (Exception exception)
                when (exception is INavigationProviderDependencyException or INavigationProviderServiceException)
            {
                var failedNavigationSessionDependencyException =
                    new FailedNavigationSessionDependencyException(
                        message: "Failed navigation session dependency error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogDependencyExceptionAsync(failedNavigationSessionDependencyException);
            }
        }

        private async ValueTask<NavigationSessionValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var navigationSessionValidationException =
                new NavigationSessionValidationException(
                    message: "Navigation session validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(navigationSessionValidationException);

            return navigationSessionValidationException;
        }

        private async ValueTask<NavigationSessionDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var navigationSessionDependencyValidationException =
                new NavigationSessionDependencyValidationException(
                    message: "Navigation session dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(navigationSessionDependencyValidationException);

            return navigationSessionDependencyValidationException;
        }

        private async ValueTask<NavigationSessionDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var navigationSessionDependencyException =
                new NavigationSessionDependencyException(
                    message: "Navigation session dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(navigationSessionDependencyException);

            return navigationSessionDependencyException;
        }
    }
}
