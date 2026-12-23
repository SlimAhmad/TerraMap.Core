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
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxRoutes.Exceptions;
using Xeptions;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxRoutes
{
    internal partial class MapboxRouteService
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

                var timeoutMapboxRouteException =
                    new TimeoutMapboxRouteException(
                        message: "Failed Mapbox route timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutMapboxRouteException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullMapboxRouteRequestException nullMapboxRouteRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullMapboxRouteRequestException);
            }
            catch (InvalidMapboxRouteRequestException invalidMapboxRouteRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidMapboxRouteRequestException);
            }
            catch (RejectedMapboxRouteException rejectedMapboxRouteException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(rejectedMapboxRouteException);
            }
            catch (HttpRequestException httpRequestException)
                when (httpRequestException.StatusCode is null
                    or HttpStatusCode.Unauthorized
                    or HttpStatusCode.Forbidden
                    or HttpStatusCode.NotFound)
            {
                var failedMapboxRouteDependencyException =
                    new FailedMapboxRouteDependencyException(
                        message: "Failed Mapbox route dependency error occurred, contact support.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogCriticalDependencyExceptionAsync(
                    failedMapboxRouteDependencyException);
            }
            catch (HttpRequestException httpRequestException)
            {
                var failedMapboxRouteDependencyException =
                    new FailedMapboxRouteDependencyException(
                        message: "Failed Mapbox route dependency error occurred, contact support.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedMapboxRouteDependencyException);
            }
            catch (JsonException jsonException)
            {
                var failedMapboxRouteDependencyException =
                    new FailedMapboxRouteDependencyException(
                        message: "Failed Mapbox route dependency error occurred, contact support.",
                        innerException: jsonException,
                        data: jsonException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedMapboxRouteDependencyException);
            }
            catch (Exception exception)
            {
                var failedMapboxRouteServiceException =
                    new FailedMapboxRouteServiceException(
                        message: "Failed Mapbox route service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedMapboxRouteServiceException);
            }
        }

        private async ValueTask<MapboxRouteValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var mapboxRouteValidationException =
                new MapboxRouteValidationException(
                    message: "Mapbox route validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxRouteValidationException);

            return mapboxRouteValidationException;
        }

        private async ValueTask<MapboxRouteDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var mapboxRouteDependencyValidationException =
                new MapboxRouteDependencyValidationException(
                    message: "Mapbox route dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxRouteDependencyValidationException);

            return mapboxRouteDependencyValidationException;
        }

        private async ValueTask<MapboxRouteDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
            Xeption exception)
        {
            var mapboxRouteDependencyException =
                new MapboxRouteDependencyException(
                    message: "Mapbox route dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogCriticalAsync(mapboxRouteDependencyException);

            return mapboxRouteDependencyException;
        }

        private async ValueTask<MapboxRouteDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var mapboxRouteDependencyException =
                new MapboxRouteDependencyException(
                    message: "Mapbox route dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxRouteDependencyException);

            return mapboxRouteDependencyException;
        }

        private async ValueTask<MapboxRouteServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var mapboxRouteServiceException =
                new MapboxRouteServiceException(
                    message: "Mapbox route service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxRouteServiceException);

            return mapboxRouteServiceException;
        }
    }
}
