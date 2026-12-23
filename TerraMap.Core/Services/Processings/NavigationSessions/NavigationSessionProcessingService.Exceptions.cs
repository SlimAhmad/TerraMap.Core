// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using TerraMap.Core.Models.Services.Foundations.NavigationSessions.Exceptions;
using TerraMap.Core.Models.Services.Processings.NavigationSessions.Exceptions;
using Xeptions;

namespace TerraMap.Core.Services.Processings.NavigationSessions
{
    internal partial class NavigationSessionProcessingService
    {
        private delegate ValueTask<T> ReturningFunction<T>();

        private async ValueTask<T> TryCatch<T>(ReturningFunction<T> returningFunction)
        {
            try
            {
                return await returningFunction();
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
        }

        private async ValueTask<NavigationSessionProcessingDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var navigationSessionProcessingDependencyValidationException =
                new NavigationSessionProcessingDependencyValidationException(
                    message: "Navigation session processing dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(navigationSessionProcessingDependencyValidationException);

            return navigationSessionProcessingDependencyValidationException;
        }
    }
}
