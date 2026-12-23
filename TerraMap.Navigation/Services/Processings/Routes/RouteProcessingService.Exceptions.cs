// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Navigation.Models.Services.Foundations.Routes.Exceptions;
using TerraMap.Navigation.Models.Services.Processings.Routes.Exceptions;
using Xeptions;

namespace TerraMap.Navigation.Services.Processings.Routes
{
    internal partial class RouteProcessingService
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

                var timeoutRouteProcessingException =
                    new TimeoutRouteProcessingException(
                        message: "Failed route processing timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutRouteProcessingException);
            }
            catch (OperationCanceledException)
            {
                throw;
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
            catch (RouteDependencyException routeDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    routeDependencyException.InnerException as Xeption);
            }
            catch (RouteServiceException routeServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    routeServiceException.InnerException as Xeption);
            }
            catch (Exception exception)
            {
                var failedRouteProcessingServiceException =
                    new FailedRouteProcessingServiceException(
                        message: "Failed route processing service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedRouteProcessingServiceException);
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

        private async ValueTask<RouteProcessingDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var routeProcessingDependencyException =
                new RouteProcessingDependencyException(
                    message: "Route processing dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(routeProcessingDependencyException);

            return routeProcessingDependencyException;
        }

        private async ValueTask<RouteProcessingServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var routeProcessingServiceException =
                new RouteProcessingServiceException(
                    message: "Route processing service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(routeProcessingServiceException);

            return routeProcessingServiceException;
        }
    }
}
