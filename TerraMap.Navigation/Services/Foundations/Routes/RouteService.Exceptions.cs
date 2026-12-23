// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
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
            ReturningRoutesFunction returningRoutesFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningRoutesFunction();
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested is false)
            {
                var timeoutException =
                    new TimeoutException("The dependency operation timed out.");

                var timeoutRouteException =
                    new TimeoutRouteException(
                        message: "Failed route timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutRouteException);
            }
            catch (OperationCanceledException)
            {
                throw;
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
            catch (Exception exception)
                when (exception is IRouteProviderDependencyException or IRouteProviderServiceException)
            {
                var failedRouteDependencyException =
                    new FailedRouteDependencyException(
                        message: "Failed route dependency error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogDependencyExceptionAsync(failedRouteDependencyException);
            }
            catch (Exception exception)
            {
                var failedRouteServiceException =
                    new FailedRouteServiceException(
                        message: "Failed route service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedRouteServiceException);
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

        private async ValueTask<RouteDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var routeDependencyException =
                new RouteDependencyException(
                    message: "Route dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(routeDependencyException);

            return routeDependencyException;
        }

        private async ValueTask<RouteServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var routeServiceException =
                new RouteServiceException(
                    message: "Route service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(routeServiceException);

            return routeServiceException;
        }
    }
}
