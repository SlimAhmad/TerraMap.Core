// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Renderers.Exceptions;
using TerraMap.Markers.Models.Services.Foundations.RouteLayers.Exceptions;
using Xeptions;

namespace TerraMap.Markers.Services.Foundations.RouteLayers
{
    internal partial class RouteLayerService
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

                var timeoutRouteLayerException =
                    new TimeoutRouteLayerException(
                        message: "Failed route layer timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutRouteLayerException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullRouteLayerException nullRouteLayerException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullRouteLayerException);
            }
            catch (InvalidRouteLayerException invalidRouteLayerException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidRouteLayerException);
            }
            catch (Exception exception)
                when (exception is IMapRendererValidationException)
            {
                var invalidRouteLayerDependencyException =
                    new InvalidRouteLayerDependencyException(
                        message: "The map refused the route, fix the errors and try again.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(invalidRouteLayerDependencyException);
            }
            catch (Exception exception)
                when (exception is IMapRendererDependencyException or IMapRendererServiceException)
            {
                var failedRouteLayerDependencyException =
                    new FailedRouteLayerDependencyException(
                        message: "Failed route layer dependency error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogDependencyExceptionAsync(failedRouteLayerDependencyException);
            }
            catch (Exception exception)
            {
                var failedRouteLayerServiceException =
                    new FailedRouteLayerServiceException(
                        message: "Failed route layer service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedRouteLayerServiceException);
            }
        }

        private async ValueTask<RouteLayerValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var routeLayerValidationException =
                new RouteLayerValidationException(
                    message: "Route layer validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(routeLayerValidationException);

            return routeLayerValidationException;
        }

        private async ValueTask<RouteLayerDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(
                Xeption exception)
        {
            var routeLayerDependencyValidationException =
                new RouteLayerDependencyValidationException(
                    message: "Route layer dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(routeLayerDependencyValidationException);

            return routeLayerDependencyValidationException;
        }

        private async ValueTask<RouteLayerDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var routeLayerDependencyException =
                new RouteLayerDependencyException(
                    message: "Route layer dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(routeLayerDependencyException);

            return routeLayerDependencyException;
        }

        private async ValueTask<RouteLayerServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var routeLayerServiceException =
                new RouteLayerServiceException(
                    message: "Route layer service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(routeLayerServiceException);

            return routeLayerServiceException;
        }
    }
}
