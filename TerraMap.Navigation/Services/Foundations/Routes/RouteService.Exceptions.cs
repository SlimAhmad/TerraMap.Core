// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TerraMap.Abstractions.Routes;
using TerraMap.Abstractions.Routes.Exceptions;
using TerraMap.Navigation.Models.Services.Foundations.Routes.Exceptions;
using Xeptions;

namespace TerraMap.Navigation.Services.Foundations.Routes
{
    internal partial class RouteService
    {
        private delegate ValueTask<List<Route>> ReturningRoutesFunction();

        private async ValueTask<List<Route>> TryCatch(
            ReturningRoutesFunction returningRoutesFunction)
        {
            try
            {
                return await returningRoutesFunction();
            }
            catch (NullRouteRequestException nullRouteRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullRouteRequestException);
            }
            catch (InvalidRouteRequestException invalidRouteRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidRouteRequestException);
            }
            catch (NotSupportedRouteException notSupportedRouteException)
            {
                throw await CreateAndLogValidationExceptionAsync(notSupportedRouteException);
            }
            catch (NotFoundRouteException notFoundRouteException)
            {
                throw await CreateAndLogValidationExceptionAsync(notFoundRouteException);
            }
            catch (Exception exception)
                when (exception is IRouteProviderValidationException)
            {
                var rejectedRouteException =
                    new RejectedRouteException(
                        message: "Route request was rejected by the provider, fix the errors and try again.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(rejectedRouteException);
            }
        }

        private async ValueTask<RouteValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var routeValidationException =
                new RouteValidationException(
                    message: "Route validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(routeValidationException);

            return routeValidationException;
        }

        private async ValueTask<RouteDependencyValidationException> CreateAndLogDependencyValidationExceptionAsync(
            Xeption exception)
        {
            var routeDependencyValidationException =
                new RouteDependencyValidationException(
                    message: "Route dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(routeDependencyValidationException);

            return routeDependencyValidationException;
        }
    }
}
