// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Tiles;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxTiles.Exceptions;
using Xeptions;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxTiles
{
    internal partial class MapboxTileService
    {
        private delegate ValueTask<Tile> ReturningTileFunction();

        private async ValueTask<Tile> TryCatch(
            ReturningTileFunction returningTileFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningTileFunction();
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested is false)
            {
                var timeoutException =
                    new TimeoutException("The dependency operation timed out.");

                var timeoutMapboxTileException =
                    new TimeoutMapboxTileException(
                        message: "Failed Mapbox tile timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutMapboxTileException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullMapboxTileCoordinateException nullMapboxTileCoordinateException)
            {
                throw await CreateAndLogValidationExceptionAsync(
                    nullMapboxTileCoordinateException);
            }
            catch (InvalidMapboxTileCoordinateException invalidMapboxTileCoordinateException)
            {
                throw await CreateAndLogValidationExceptionAsync(
                    invalidMapboxTileCoordinateException);
            }
            catch (HttpRequestException httpRequestException)
                when (httpRequestException.StatusCode is HttpStatusCode.BadRequest
                    or HttpStatusCode.UnprocessableEntity)
            {
                var rejectedMapboxTileException =
                    new RejectedMapboxTileException(
                        message: "Tile request was rejected by the server, fix the errors and try again.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(
                    rejectedMapboxTileException);
            }
            catch (HttpRequestException httpRequestException)
                when (httpRequestException.StatusCode is null
                    or HttpStatusCode.Unauthorized
                    or HttpStatusCode.Forbidden
                    or HttpStatusCode.NotFound
                    or HttpStatusCode.Gone)
            {
                var failedMapboxTileDependencyException =
                    new FailedMapboxTileDependencyException(
                        message: "Failed Mapbox tile dependency error occurred, contact support.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogCriticalDependencyExceptionAsync(
                    failedMapboxTileDependencyException);
            }
            catch (HttpRequestException httpRequestException)
            {
                var failedMapboxTileDependencyException =
                    new FailedMapboxTileDependencyException(
                        message: "Failed Mapbox tile dependency error occurred, contact support.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedMapboxTileDependencyException);
            }
            catch (Exception exception)
            {
                var failedMapboxTileServiceException =
                    new FailedMapboxTileServiceException(
                        message: "Failed Mapbox tile service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedMapboxTileServiceException);
            }
        }

        private async ValueTask<MapboxTileValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var mapboxTileValidationException =
                new MapboxTileValidationException(
                    message: "Mapbox tile validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxTileValidationException);

            return mapboxTileValidationException;
        }

        private async ValueTask<MapboxTileDependencyValidationException> CreateAndLogDependencyValidationExceptionAsync(
            Xeption exception)
        {
            var mapboxTileDependencyValidationException =
                new MapboxTileDependencyValidationException(
                    message: "Mapbox tile dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxTileDependencyValidationException);

            return mapboxTileDependencyValidationException;
        }

        private async ValueTask<MapboxTileDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
            Xeption exception)
        {
            var mapboxTileDependencyException =
                new MapboxTileDependencyException(
                    message: "Mapbox tile dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogCriticalAsync(mapboxTileDependencyException);

            return mapboxTileDependencyException;
        }

        private async ValueTask<MapboxTileDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var mapboxTileDependencyException =
                new MapboxTileDependencyException(
                    message: "Mapbox tile dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxTileDependencyException);

            return mapboxTileDependencyException;
        }

        private async ValueTask<MapboxTileServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var mapboxTileServiceException =
                new MapboxTileServiceException(
                    message: "Mapbox tile service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxTileServiceException);

            return mapboxTileServiceException;
        }
    }
}
