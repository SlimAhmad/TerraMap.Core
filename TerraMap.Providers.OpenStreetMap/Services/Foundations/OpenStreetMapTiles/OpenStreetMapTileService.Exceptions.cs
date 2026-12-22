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
using TerraMap.Providers.OpenStreetMap.Models.Services.Foundations.OpenStreetMapTiles.Exceptions;
using Xeptions;

namespace TerraMap.Providers.OpenStreetMap.Services.Foundations.OpenStreetMapTiles
{
    internal partial class OpenStreetMapTileService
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

                var timeoutOpenStreetMapTileException =
                    new TimeoutOpenStreetMapTileException(
                        message: "Failed OpenStreetMap tile timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutOpenStreetMapTileException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullOpenStreetMapTileCoordinateException nullOpenStreetMapTileCoordinateException)
            {
                throw await CreateAndLogValidationExceptionAsync(
                    nullOpenStreetMapTileCoordinateException);
            }
            catch (InvalidOpenStreetMapTileCoordinateException invalidOpenStreetMapTileCoordinateException)
            {
                throw await CreateAndLogValidationExceptionAsync(
                    invalidOpenStreetMapTileCoordinateException);
            }
            catch (HttpRequestException httpRequestException)
                when (httpRequestException.StatusCode is HttpStatusCode.NotFound)
            {
                // A server without a tile at this address isn't an error, for example out at sea.
                return null;
            }
            catch (HttpRequestException httpRequestException)
                when (httpRequestException.StatusCode is HttpStatusCode.BadRequest)
            {
                var rejectedOpenStreetMapTileException =
                    new RejectedOpenStreetMapTileException(
                        message: "Tile request was rejected by the server, fix the errors and try again.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(
                    rejectedOpenStreetMapTileException);
            }
            catch (HttpRequestException httpRequestException)
                when (httpRequestException.StatusCode is null
                    or HttpStatusCode.Unauthorized
                    or HttpStatusCode.Forbidden)
            {
                var failedOpenStreetMapTileDependencyException =
                    new FailedOpenStreetMapTileDependencyException(
                        message: "Failed OpenStreetMap tile dependency error occurred, contact support.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogCriticalDependencyExceptionAsync(
                    failedOpenStreetMapTileDependencyException);
            }
            catch (HttpRequestException httpRequestException)
            {
                var failedOpenStreetMapTileDependencyException =
                    new FailedOpenStreetMapTileDependencyException(
                        message: "Failed OpenStreetMap tile dependency error occurred, contact support.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedOpenStreetMapTileDependencyException);
            }
            catch (Exception exception)
            {
                var failedOpenStreetMapTileServiceException =
                    new FailedOpenStreetMapTileServiceException(
                        message: "Failed OpenStreetMap tile service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedOpenStreetMapTileServiceException);
            }
        }

        private async ValueTask<OpenStreetMapTileValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var openStreetMapTileValidationException =
                new OpenStreetMapTileValidationException(
                    message: "OpenStreetMap tile validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(openStreetMapTileValidationException);

            return openStreetMapTileValidationException;
        }

        private async ValueTask<OpenStreetMapTileDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var openStreetMapTileDependencyValidationException =
                new OpenStreetMapTileDependencyValidationException(
                    message: "OpenStreetMap tile dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(openStreetMapTileDependencyValidationException);

            return openStreetMapTileDependencyValidationException;
        }

        private async ValueTask<OpenStreetMapTileDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
            Xeption exception)
        {
            var openStreetMapTileDependencyException =
                new OpenStreetMapTileDependencyException(
                    message: "OpenStreetMap tile dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogCriticalAsync(openStreetMapTileDependencyException);

            return openStreetMapTileDependencyException;
        }

        private async ValueTask<OpenStreetMapTileDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var openStreetMapTileDependencyException =
                new OpenStreetMapTileDependencyException(
                    message: "OpenStreetMap tile dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(openStreetMapTileDependencyException);

            return openStreetMapTileDependencyException;
        }

        private async ValueTask<OpenStreetMapTileServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var openStreetMapTileServiceException =
                new OpenStreetMapTileServiceException(
                    message: "OpenStreetMap tile service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(openStreetMapTileServiceException);

            return openStreetMapTileServiceException;
        }
    }
}
