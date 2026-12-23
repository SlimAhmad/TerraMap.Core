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
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxPlaceSuggestions.Exceptions;
using Xeptions;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxPlaceSuggestions
{
    internal partial class MapboxPlaceSuggestionService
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

                var timeoutMapboxPlaceSuggestionException =
                    new TimeoutMapboxPlaceSuggestionException(
                        message: "Failed Mapbox place suggestion timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutMapboxPlaceSuggestionException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullMapboxPlaceSuggestionRequestException nullMapboxPlaceSuggestionRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullMapboxPlaceSuggestionRequestException);
            }
            catch (InvalidMapboxPlaceSuggestionRequestException invalidMapboxPlaceSuggestionRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidMapboxPlaceSuggestionRequestException);
            }
            catch (NullMapboxPlaceSuggestionException nullMapboxPlaceSuggestionException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullMapboxPlaceSuggestionException);
            }
            catch (InvalidMapboxPlaceSuggestionException invalidMapboxPlaceSuggestionException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidMapboxPlaceSuggestionException);
            }
            catch (RejectedMapboxPlaceSuggestionException rejectedMapboxPlaceSuggestionException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(rejectedMapboxPlaceSuggestionException);
            }
            catch (HttpRequestException httpRequestException)
                when (httpRequestException.StatusCode is null
                    or HttpStatusCode.Unauthorized
                    or HttpStatusCode.Forbidden
                    or HttpStatusCode.NotFound)
            {
                var failedMapboxPlaceSuggestionDependencyException =
                    new FailedMapboxPlaceSuggestionDependencyException(
                        message: "Failed Mapbox place suggestion dependency error occurred, contact support.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogCriticalDependencyExceptionAsync(
                    failedMapboxPlaceSuggestionDependencyException);
            }
            catch (HttpRequestException httpRequestException)
            {
                var failedMapboxPlaceSuggestionDependencyException =
                    new FailedMapboxPlaceSuggestionDependencyException(
                        message: "Failed Mapbox place suggestion dependency error occurred, contact support.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogDependencyExceptionAsync(failedMapboxPlaceSuggestionDependencyException);
            }
            catch (JsonException jsonException)
            {
                var failedMapboxPlaceSuggestionDependencyException =
                    new FailedMapboxPlaceSuggestionDependencyException(
                        message: "Failed Mapbox place suggestion dependency error occurred, contact support.",
                        innerException: jsonException,
                        data: jsonException.Data);

                throw await CreateAndLogDependencyExceptionAsync(failedMapboxPlaceSuggestionDependencyException);
            }
            catch (Exception exception)
            {
                var failedMapboxPlaceSuggestionServiceException =
                    new FailedMapboxPlaceSuggestionServiceException(
                        message: "Failed Mapbox place suggestion service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedMapboxPlaceSuggestionServiceException);
            }
        }

        private async ValueTask<MapboxPlaceSuggestionValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var mapboxPlaceSuggestionValidationException =
                new MapboxPlaceSuggestionValidationException(
                    message: "Mapbox place suggestion validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxPlaceSuggestionValidationException);

            return mapboxPlaceSuggestionValidationException;
        }

        private async ValueTask<MapboxPlaceSuggestionDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var mapboxPlaceSuggestionDependencyValidationException =
                new MapboxPlaceSuggestionDependencyValidationException(
                    message: "Mapbox place suggestion dependency validation error occurred, fix the " +
                        "errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxPlaceSuggestionDependencyValidationException);

            return mapboxPlaceSuggestionDependencyValidationException;
        }

        private async ValueTask<MapboxPlaceSuggestionDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
            Xeption exception)
        {
            var mapboxPlaceSuggestionDependencyException =
                new MapboxPlaceSuggestionDependencyException(
                    message: "Mapbox place suggestion dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogCriticalAsync(mapboxPlaceSuggestionDependencyException);

            return mapboxPlaceSuggestionDependencyException;
        }

        private async ValueTask<MapboxPlaceSuggestionDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var mapboxPlaceSuggestionDependencyException =
                new MapboxPlaceSuggestionDependencyException(
                    message: "Mapbox place suggestion dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxPlaceSuggestionDependencyException);

            return mapboxPlaceSuggestionDependencyException;
        }

        private async ValueTask<MapboxPlaceSuggestionServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var mapboxPlaceSuggestionServiceException =
                new MapboxPlaceSuggestionServiceException(
                    message: "Mapbox place suggestion service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxPlaceSuggestionServiceException);

            return mapboxPlaceSuggestionServiceException;
        }
    }
}
