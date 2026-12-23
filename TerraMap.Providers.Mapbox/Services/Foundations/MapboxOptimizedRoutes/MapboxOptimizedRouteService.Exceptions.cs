// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.OptimizedRoutes;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxOptimizedRoutes.Exceptions;
using Xeptions;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxOptimizedRoutes
{
    internal partial class MapboxOptimizedRouteService
    {
        private delegate ValueTask<OptimizedRoute> ReturningOptimizedRouteFunction();

        private async ValueTask<OptimizedRoute> TryCatch(
            ReturningOptimizedRouteFunction returningOptimizedRouteFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningOptimizedRouteFunction();
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested is false)
            {
                var timeoutException =
                    new TimeoutException("The dependency operation timed out.");

                var timeoutMapboxOptimizedRouteException =
                    new TimeoutMapboxOptimizedRouteException(
                        message: "Failed Mapbox optimized route timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutMapboxOptimizedRouteException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullMapboxOptimizedRouteRequestException nullMapboxOptimizedRouteRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullMapboxOptimizedRouteRequestException);
            }
            catch (InvalidMapboxOptimizedRouteRequestException invalidMapboxOptimizedRouteRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidMapboxOptimizedRouteRequestException);
            }
            catch (RejectedMapboxOptimizedRouteException rejectedMapboxOptimizedRouteException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(rejectedMapboxOptimizedRouteException);
            }
            catch (HttpRequestException httpRequestException)
                when (httpRequestException.StatusCode is null
                    or HttpStatusCode.Unauthorized
                    or HttpStatusCode.Forbidden
                    or HttpStatusCode.NotFound)
            {
                var failedMapboxOptimizedRouteDependencyException =
                    new FailedMapboxOptimizedRouteDependencyException(
                        message: "Failed Mapbox optimized route dependency error occurred, contact support.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogCriticalDependencyExceptionAsync(
                    failedMapboxOptimizedRouteDependencyException);
            }
            catch (HttpRequestException httpRequestException)
            {
                var failedMapboxOptimizedRouteDependencyException =
                    new FailedMapboxOptimizedRouteDependencyException(
                        message: "Failed Mapbox optimized route dependency error occurred, contact support.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedMapboxOptimizedRouteDependencyException);
            }
            catch (JsonException jsonException)
            {
                var failedMapboxOptimizedRouteDependencyException =
                    new FailedMapboxOptimizedRouteDependencyException(
                        message: "Failed Mapbox optimized route dependency error occurred, contact support.",
                        innerException: jsonException,
                        data: jsonException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedMapboxOptimizedRouteDependencyException);
            }
            catch (Exception exception)
            {
                var failedMapboxOptimizedRouteServiceException =
                    new FailedMapboxOptimizedRouteServiceException(
                        message: "Failed Mapbox optimized route service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedMapboxOptimizedRouteServiceException);
            }
        }

        private async ValueTask<MapboxOptimizedRouteValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var mapboxOptimizedRouteValidationException =
                new MapboxOptimizedRouteValidationException(
                    message: "Mapbox optimized route validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxOptimizedRouteValidationException);

            return mapboxOptimizedRouteValidationException;
        }

        private async ValueTask<MapboxOptimizedRouteDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var mapboxOptimizedRouteDependencyValidationException =
                new MapboxOptimizedRouteDependencyValidationException(
                    message: "Mapbox optimized route dependency validation error occurred, " +
                        "fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxOptimizedRouteDependencyValidationException);

            return mapboxOptimizedRouteDependencyValidationException;
        }

        private async ValueTask<MapboxOptimizedRouteDependencyException>
            CreateAndLogCriticalDependencyExceptionAsync(Xeption exception)
        {
            var mapboxOptimizedRouteDependencyException =
                new MapboxOptimizedRouteDependencyException(
                    message: "Mapbox optimized route dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogCriticalAsync(mapboxOptimizedRouteDependencyException);

            return mapboxOptimizedRouteDependencyException;
        }

        private async ValueTask<MapboxOptimizedRouteDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var mapboxOptimizedRouteDependencyException =
                new MapboxOptimizedRouteDependencyException(
                    message: "Mapbox optimized route dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxOptimizedRouteDependencyException);

            return mapboxOptimizedRouteDependencyException;
        }

        private async ValueTask<MapboxOptimizedRouteServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var mapboxOptimizedRouteServiceException =
                new MapboxOptimizedRouteServiceException(
                    message: "Mapbox optimized route service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxOptimizedRouteServiceException);

            return mapboxOptimizedRouteServiceException;
        }
    }
}
