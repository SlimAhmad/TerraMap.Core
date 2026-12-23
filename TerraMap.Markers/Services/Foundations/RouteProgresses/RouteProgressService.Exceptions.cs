// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Markers.Models.Services.Foundations.RouteProgresses.Exceptions;
using Xeptions;

namespace TerraMap.Markers.Services.Foundations.RouteProgresses
{
    internal partial class RouteProgressService
    {
        private delegate ValueTask ReturningNothingFunction();
        private delegate ValueTask<T> ReturningFunction<T>();

        private async ValueTask TryCatch(
            ReturningNothingFunction returningNothingFunction,
            CancellationToken cancellationToken)
        {
            await TryCatch(
                async () =>
                {
                    await returningNothingFunction();

                    return true;
                },
                cancellationToken);
        }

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

                var timeoutRouteProgressException =
                    new TimeoutRouteProgressException(
                        message: "Failed route progress timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutRouteProgressException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullRouteProgressException nullRouteProgressException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullRouteProgressException);
            }
            catch (InvalidRouteProgressException invalidRouteProgressException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidRouteProgressException);
            }
            catch (Exception exception)
            {
                var failedRouteProgressServiceException =
                    new FailedRouteProgressServiceException(
                        message: "Failed route progress service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedRouteProgressServiceException);
            }
        }

        private async ValueTask<RouteProgressValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var routeProgressValidationException =
                new RouteProgressValidationException(
                    message: "Route progress validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(routeProgressValidationException);

            return routeProgressValidationException;
        }

        private async ValueTask<RouteProgressDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var routeProgressDependencyException =
                new RouteProgressDependencyException(
                    message: "Route progress dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(routeProgressDependencyException);

            return routeProgressDependencyException;
        }

        private async ValueTask<RouteProgressServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var routeProgressServiceException =
                new RouteProgressServiceException(
                    message: "Route progress service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(routeProgressServiceException);

            return routeProgressServiceException;
        }
    }
}
