// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using TerraMap.Core.Models.Services.Coordinations.NavigationSessions.Exceptions;
using Xeptions;

namespace TerraMap.Core.Services.Coordinations.NavigationSessions
{
    internal partial class NavigationCoordinationService
    {
        private delegate ValueTask<T> ReturningFunction<T>();

        private async ValueTask<T> TryCatch<T>(ReturningFunction<T> returningFunction)
        {
            try
            {
                return await returningFunction();
            }
            catch (NullNavigationCoordinationException nullNavigationCoordinationException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullNavigationCoordinationException);
            }
            catch (NotFoundNavigationCoordinationException notFoundNavigationCoordinationException)
            {
                throw await CreateAndLogValidationExceptionAsync(notFoundNavigationCoordinationException);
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
    }
}
