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
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxRouteMatrices.Exceptions;
using Xeptions;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxRouteMatrices
{
    internal partial class MapboxRouteMatrixService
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

                var timeoutMapboxRouteMatrixException =
                    new TimeoutMapboxRouteMatrixException(
                        message: "Failed Mapbox route matrix timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutMapboxRouteMatrixException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullMapboxRouteMatrixRequestException nullMapboxRouteMatrixRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullMapboxRouteMatrixRequestException);
            }
            catch (InvalidMapboxRouteMatrixRequestException invalidMapboxRouteMatrixRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidMapboxRouteMatrixRequestException);
            }
            catch (RejectedMapboxRouteMatrixException rejectedMapboxRouteMatrixException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(rejectedMapboxRouteMatrixException);
            }
            catch (HttpRequestException httpRequestException)
                when (httpRequestException.StatusCode is null
                    or HttpStatusCode.Unauthorized
                    or HttpStatusCode.Forbidden
                    or HttpStatusCode.NotFound)
            {
                var failedMapboxRouteMatrixDependencyException =
                    new FailedMapboxRouteMatrixDependencyException(
                        message: "Failed Mapbox route matrix dependency error occurred, contact support.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogCriticalDependencyExceptionAsync(
                    failedMapboxRouteMatrixDependencyException);
            }
            catch (HttpRequestException httpRequestException)
            {
                var failedMapboxRouteMatrixDependencyException =
                    new FailedMapboxRouteMatrixDependencyException(
                        message: "Failed Mapbox route matrix dependency error occurred, contact support.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedMapboxRouteMatrixDependencyException);
            }
            catch (JsonException jsonException)
            {
                var failedMapboxRouteMatrixDependencyException =
                    new FailedMapboxRouteMatrixDependencyException(
                        message: "Failed Mapbox route matrix dependency error occurred, contact support.",
                        innerException: jsonException,
                        data: jsonException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedMapboxRouteMatrixDependencyException);
            }
            catch (Exception exception)
            {
                var failedMapboxRouteMatrixServiceException =
                    new FailedMapboxRouteMatrixServiceException(
                        message: "Failed Mapbox route matrix service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedMapboxRouteMatrixServiceException);
            }
        }

        private async ValueTask<MapboxRouteMatrixValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var mapboxRouteMatrixValidationException =
                new MapboxRouteMatrixValidationException(
                    message: "Mapbox route matrix validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxRouteMatrixValidationException);

            return mapboxRouteMatrixValidationException;
        }

        private async ValueTask<MapboxRouteMatrixDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var mapboxRouteMatrixDependencyValidationException =
                new MapboxRouteMatrixDependencyValidationException(
                    message: "Mapbox route matrix dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxRouteMatrixDependencyValidationException);

            return mapboxRouteMatrixDependencyValidationException;
        }

        private async ValueTask<MapboxRouteMatrixDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
            Xeption exception)
        {
            var mapboxRouteMatrixDependencyException =
                new MapboxRouteMatrixDependencyException(
                    message: "Mapbox route matrix dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogCriticalAsync(mapboxRouteMatrixDependencyException);

            return mapboxRouteMatrixDependencyException;
        }

        private async ValueTask<MapboxRouteMatrixDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var mapboxRouteMatrixDependencyException =
                new MapboxRouteMatrixDependencyException(
                    message: "Mapbox route matrix dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxRouteMatrixDependencyException);

            return mapboxRouteMatrixDependencyException;
        }

        private async ValueTask<MapboxRouteMatrixServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var mapboxRouteMatrixServiceException =
                new MapboxRouteMatrixServiceException(
                    message: "Mapbox route matrix service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxRouteMatrixServiceException);

            return mapboxRouteMatrixServiceException;
        }
    }
}
