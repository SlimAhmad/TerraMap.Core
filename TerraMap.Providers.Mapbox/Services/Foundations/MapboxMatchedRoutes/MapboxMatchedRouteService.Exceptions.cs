// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.MatchedRoutes;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxMatchedRoutes.Exceptions;
using Xeptions;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxMatchedRoutes
{
    internal partial class MapboxMatchedRouteService
    {
        private delegate ValueTask<List<MatchedRoute>> ReturningMatchedRoutesFunction();

        private async ValueTask<List<MatchedRoute>> TryCatch(
            ReturningMatchedRoutesFunction returningMatchedRoutesFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningMatchedRoutesFunction();
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested is false)
            {
                var timeoutException =
                    new TimeoutException("The dependency operation timed out.");

                var timeoutMapboxMatchedRouteException =
                    new TimeoutMapboxMatchedRouteException(
                        message: "Failed Mapbox matched route timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutMapboxMatchedRouteException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullMapboxMatchedRouteRequestException nullMapboxMatchedRouteRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullMapboxMatchedRouteRequestException);
            }
            catch (InvalidMapboxMatchedRouteRequestException invalidMapboxMatchedRouteRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidMapboxMatchedRouteRequestException);
            }
            catch (RejectedMapboxMatchedRouteException rejectedMapboxMatchedRouteException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(rejectedMapboxMatchedRouteException);
            }
            catch (HttpRequestException httpRequestException)
                when (httpRequestException.StatusCode is null
                    or HttpStatusCode.Unauthorized
                    or HttpStatusCode.Forbidden
                    or HttpStatusCode.NotFound)
            {
                var failedMapboxMatchedRouteDependencyException =
                    new FailedMapboxMatchedRouteDependencyException(
                        message: "Failed Mapbox matched route dependency error occurred, contact support.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogCriticalDependencyExceptionAsync(
                    failedMapboxMatchedRouteDependencyException);
            }
            catch (HttpRequestException httpRequestException)
            {
                var failedMapboxMatchedRouteDependencyException =
                    new FailedMapboxMatchedRouteDependencyException(
                        message: "Failed Mapbox matched route dependency error occurred, contact support.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedMapboxMatchedRouteDependencyException);
            }
            catch (JsonException jsonException)
            {
                var failedMapboxMatchedRouteDependencyException =
                    new FailedMapboxMatchedRouteDependencyException(
                        message: "Failed Mapbox matched route dependency error occurred, contact support.",
                        innerException: jsonException,
                        data: jsonException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedMapboxMatchedRouteDependencyException);
            }
            catch (Exception exception)
            {
                var failedMapboxMatchedRouteServiceException =
                    new FailedMapboxMatchedRouteServiceException(
                        message: "Failed Mapbox matched route service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedMapboxMatchedRouteServiceException);
            }
        }

        private async ValueTask<MapboxMatchedRouteValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var mapboxMatchedRouteValidationException =
                new MapboxMatchedRouteValidationException(
                    message: "Mapbox matched route validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxMatchedRouteValidationException);

            return mapboxMatchedRouteValidationException;
        }

        private async ValueTask<MapboxMatchedRouteDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var mapboxMatchedRouteDependencyValidationException =
                new MapboxMatchedRouteDependencyValidationException(
                    message: "Mapbox matched route dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxMatchedRouteDependencyValidationException);

            return mapboxMatchedRouteDependencyValidationException;
        }

        private async ValueTask<MapboxMatchedRouteDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
            Xeption exception)
        {
            var mapboxMatchedRouteDependencyException =
                new MapboxMatchedRouteDependencyException(
                    message: "Mapbox matched route dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogCriticalAsync(mapboxMatchedRouteDependencyException);

            return mapboxMatchedRouteDependencyException;
        }

        private async ValueTask<MapboxMatchedRouteDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var mapboxMatchedRouteDependencyException =
                new MapboxMatchedRouteDependencyException(
                    message: "Mapbox matched route dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxMatchedRouteDependencyException);

            return mapboxMatchedRouteDependencyException;
        }

        private async ValueTask<MapboxMatchedRouteServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var mapboxMatchedRouteServiceException =
                new MapboxMatchedRouteServiceException(
                    message: "Mapbox matched route service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxMatchedRouteServiceException);

            return mapboxMatchedRouteServiceException;
        }
    }
}
