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
using TerraMap.Abstractions.Places;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxPlaces.Exceptions;
using Xeptions;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxPlaces
{
    internal partial class MapboxPlaceService
    {
        private delegate ValueTask<List<Place>> ReturningPlacesFunction();

        private async ValueTask<List<Place>> TryCatch(
            ReturningPlacesFunction returningPlacesFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningPlacesFunction();
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested is false)
            {
                var timeoutException =
                    new TimeoutException("The dependency operation timed out.");

                var timeoutMapboxPlaceException =
                    new TimeoutMapboxPlaceException(
                        message: "Failed Mapbox place timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutMapboxPlaceException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullMapboxPlaceRequestException nullMapboxPlaceRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullMapboxPlaceRequestException);
            }
            catch (InvalidMapboxPlaceRequestException invalidMapboxPlaceRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidMapboxPlaceRequestException);
            }
            catch (RejectedMapboxPlaceException rejectedMapboxPlaceException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(rejectedMapboxPlaceException);
            }
            catch (HttpRequestException httpRequestException)
                when (httpRequestException.StatusCode is null
                    or HttpStatusCode.Unauthorized
                    or HttpStatusCode.Forbidden
                    or HttpStatusCode.NotFound)
            {
                var failedMapboxPlaceDependencyException =
                    new FailedMapboxPlaceDependencyException(
                        message: "Failed Mapbox place dependency error occurred, contact support.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogCriticalDependencyExceptionAsync(
                    failedMapboxPlaceDependencyException);
            }
            catch (HttpRequestException httpRequestException)
            {
                var failedMapboxPlaceDependencyException =
                    new FailedMapboxPlaceDependencyException(
                        message: "Failed Mapbox place dependency error occurred, contact support.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedMapboxPlaceDependencyException);
            }
            catch (JsonException jsonException)
            {
                var failedMapboxPlaceDependencyException =
                    new FailedMapboxPlaceDependencyException(
                        message: "Failed Mapbox place dependency error occurred, contact support.",
                        innerException: jsonException,
                        data: jsonException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedMapboxPlaceDependencyException);
            }
            catch (Exception exception)
            {
                var failedMapboxPlaceServiceException =
                    new FailedMapboxPlaceServiceException(
                        message: "Failed Mapbox place service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedMapboxPlaceServiceException);
            }
        }

        private async ValueTask<MapboxPlaceValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var mapboxPlaceValidationException =
                new MapboxPlaceValidationException(
                    message: "Mapbox place validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxPlaceValidationException);

            return mapboxPlaceValidationException;
        }

        private async ValueTask<MapboxPlaceDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var mapboxPlaceDependencyValidationException =
                new MapboxPlaceDependencyValidationException(
                    message: "Mapbox place dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxPlaceDependencyValidationException);

            return mapboxPlaceDependencyValidationException;
        }

        private async ValueTask<MapboxPlaceDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
            Xeption exception)
        {
            var mapboxPlaceDependencyException =
                new MapboxPlaceDependencyException(
                    message: "Mapbox place dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogCriticalAsync(mapboxPlaceDependencyException);

            return mapboxPlaceDependencyException;
        }

        private async ValueTask<MapboxPlaceDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var mapboxPlaceDependencyException =
                new MapboxPlaceDependencyException(
                    message: "Mapbox place dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxPlaceDependencyException);

            return mapboxPlaceDependencyException;
        }

        private async ValueTask<MapboxPlaceServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var mapboxPlaceServiceException =
                new MapboxPlaceServiceException(
                    message: "Mapbox place service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxPlaceServiceException);

            return mapboxPlaceServiceException;
        }
    }
}
