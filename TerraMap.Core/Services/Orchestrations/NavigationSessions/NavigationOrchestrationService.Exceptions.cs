// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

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

        private async ValueTask<T> TryCatch<T>(ReturningFunction<T> returningFunction)
        {
            try
            {
                return await returningFunction();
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
                    message: "Navigation orchestration dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(navigationOrchestrationDependencyValidationException);

            return navigationOrchestrationDependencyValidationException;
        }
    }
}
