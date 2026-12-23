// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;

using System.Threading.Tasks;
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
    }
}
