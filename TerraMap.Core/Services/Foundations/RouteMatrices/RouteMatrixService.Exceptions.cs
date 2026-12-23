// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Abstractions.RouteMatrices.Exceptions;
using TerraMap.Core.Models.Services.Foundations.RouteMatrices.Exceptions;
using Xeptions;

namespace TerraMap.Core.Services.Foundations.RouteMatrices
{
    internal partial class RouteMatrixService
    {
        private delegate ValueTask<RouteMatrix> ReturningRouteMatrixFunction();

        private async ValueTask<RouteMatrix> TryCatch(
            ReturningRouteMatrixFunction returningRouteMatrixFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningRouteMatrixFunction();
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested is false)
            {
                var timeoutException =
                    new TimeoutException("The dependency operation timed out.");

                var timeoutRouteMatrixException =
                    new TimeoutRouteMatrixException(
                        message: "Failed route matrix timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutRouteMatrixException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullRouteMatrixRequestException nullRouteMatrixRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullRouteMatrixRequestException);
            }
            catch (InvalidRouteMatrixRequestException invalidRouteMatrixRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidRouteMatrixRequestException);
            }
            catch (NotSupportedRouteMatrixException notSupportedRouteMatrixException)
            {
                throw await CreateAndLogValidationExceptionAsync(notSupportedRouteMatrixException);
            }
            catch (Exception exception)
                when (exception is IRouteMatrixProviderValidationException)
            {
                var rejectedRouteMatrixException =
                    new RejectedRouteMatrixException(
                        message: "Route matrix request was rejected by the provider, fix the errors and try again.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(rejectedRouteMatrixException);
            }
            catch (Exception exception)
                when (exception is IRouteMatrixProviderDependencyException or IRouteMatrixProviderServiceException)
            {
                var failedRouteMatrixDependencyException =
                    new FailedRouteMatrixDependencyException(
                        message: "Failed route matrix dependency error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogDependencyExceptionAsync(failedRouteMatrixDependencyException);
            }
            catch (Exception exception)
            {
                var failedRouteMatrixServiceException =
                    new FailedRouteMatrixServiceException(
                        message: "Failed route matrix service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedRouteMatrixServiceException);
            }
        }

        private async ValueTask<RouteMatrixValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var routeMatrixValidationException =
                new RouteMatrixValidationException(
                    message: "Route matrix validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(routeMatrixValidationException);

            return routeMatrixValidationException;
        }

        private async ValueTask<RouteMatrixDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var routeMatrixDependencyValidationException =
                new RouteMatrixDependencyValidationException(
                    message: "Route matrix dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(routeMatrixDependencyValidationException);

            return routeMatrixDependencyValidationException;
        }

        private async ValueTask<RouteMatrixDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var routeMatrixDependencyException =
                new RouteMatrixDependencyException(
                    message: "Route matrix dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(routeMatrixDependencyException);

            return routeMatrixDependencyException;
        }

        private async ValueTask<RouteMatrixServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var routeMatrixServiceException =
                new RouteMatrixServiceException(
                    message: "Route matrix service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(routeMatrixServiceException);

            return routeMatrixServiceException;
        }
    }
}
