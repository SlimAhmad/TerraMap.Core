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
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxTrips.Exceptions;
using Xeptions;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxTrips
{
    internal partial class MapboxTripService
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

                var timeoutMapboxTripException =
                    new TimeoutMapboxTripException(
                        message: "Failed Mapbox trip timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutMapboxTripException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullMapboxTripRequestException nullMapboxTripRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullMapboxTripRequestException);
            }
            catch (InvalidMapboxTripRequestException invalidMapboxTripRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidMapboxTripRequestException);
            }
            catch (InvalidMapboxTripException invalidMapboxTripException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidMapboxTripException);
            }
            catch (NotFoundMapboxTripException notFoundMapboxTripException)
            {
                throw await CreateAndLogValidationExceptionAsync(notFoundMapboxTripException);
            }
            catch (RejectedMapboxTripException rejectedMapboxTripException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(rejectedMapboxTripException);
            }
            catch (HttpRequestException httpRequestException)
                when (httpRequestException.StatusCode is null
                    or HttpStatusCode.Unauthorized
                    or HttpStatusCode.Forbidden
                    or HttpStatusCode.NotFound)
            {
                var failedMapboxTripDependencyException =
                    new FailedMapboxTripDependencyException(
                        message: "Failed Mapbox trip dependency error occurred, contact support.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogCriticalDependencyExceptionAsync(failedMapboxTripDependencyException);
            }
            catch (HttpRequestException httpRequestException)
            {
                var failedMapboxTripDependencyException =
                    new FailedMapboxTripDependencyException(
                        message: "Failed Mapbox trip dependency error occurred, contact support.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogDependencyExceptionAsync(failedMapboxTripDependencyException);
            }
            catch (JsonException jsonException)
            {
                var failedMapboxTripDependencyException =
                    new FailedMapboxTripDependencyException(
                        message: "Failed Mapbox trip dependency error occurred, contact support.",
                        innerException: jsonException,
                        data: jsonException.Data);

                throw await CreateAndLogDependencyExceptionAsync(failedMapboxTripDependencyException);
            }
            catch (Exception exception)
            {
                var failedMapboxTripServiceException =
                    new FailedMapboxTripServiceException(
                        message: "Failed Mapbox trip service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedMapboxTripServiceException);
            }
        }

        private async ValueTask<MapboxTripValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var mapboxTripValidationException =
                new MapboxTripValidationException(
                    message: "Mapbox trip validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxTripValidationException);

            return mapboxTripValidationException;
        }

        private async ValueTask<MapboxTripDependencyValidationException> CreateAndLogDependencyValidationExceptionAsync(
            Xeption exception)
        {
            var mapboxTripDependencyValidationException =
                new MapboxTripDependencyValidationException(
                    message: "Mapbox trip dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxTripDependencyValidationException);

            return mapboxTripDependencyValidationException;
        }

        private async ValueTask<MapboxTripDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
            Xeption exception)
        {
            var mapboxTripDependencyException =
                new MapboxTripDependencyException(
                    message: "Mapbox trip dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogCriticalAsync(mapboxTripDependencyException);

            return mapboxTripDependencyException;
        }

        private async ValueTask<MapboxTripDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var mapboxTripDependencyException =
                new MapboxTripDependencyException(
                    message: "Mapbox trip dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxTripDependencyException);

            return mapboxTripDependencyException;
        }

        private async ValueTask<MapboxTripServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var mapboxTripServiceException =
                new MapboxTripServiceException(
                    message: "Mapbox trip service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxTripServiceException);

            return mapboxTripServiceException;
        }
    }
}
