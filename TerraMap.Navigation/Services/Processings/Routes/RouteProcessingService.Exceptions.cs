// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using TerraMap.Navigation.Models.Services.Foundations.Routes.Exceptions;
using TerraMap.Navigation.Models.Services.Processings.Routes.Exceptions;
using Xeptions;

namespace TerraMap.Navigation.Services.Processings.Routes
{
    internal partial class RouteProcessingService
    {
        private delegate ValueTask<T> ReturningFunction<T>();

        private async ValueTask<T> TryCatch<T>(ReturningFunction<T> returningFunction)
        {
            try
            {
                return await returningFunction();
            }
            catch (RouteValidationException routeValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    routeValidationException.InnerException as Xeption);
            }
            catch (RouteDependencyValidationException routeDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    routeDependencyValidationException.InnerException as Xeption);
            }
        }

        private async ValueTask<RouteProcessingDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var routeProcessingDependencyValidationException =
                new RouteProcessingDependencyValidationException(
                    message: "Route processing dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(routeProcessingDependencyValidationException);

            return routeProcessingDependencyValidationException;
        }
    }
}
