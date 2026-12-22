// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Core.Models.Clients.Capabilities.Exceptions;
using TerraMap.Core.Models.Clients.Tiles.Exceptions;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.MapTiles.Exceptions;
using Xeptions;

namespace TerraMap.Rendering.MapLibre.Services.Foundations.MapTiles
{
    internal partial class MapTileService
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

                var timeoutMapTileException =
                    new TimeoutMapTileException(
                        message: "Failed map tile timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutMapTileException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullMapTileException nullMapTileException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullMapTileException);
            }
            catch (InvalidMapTileException invalidMapTileException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidMapTileException);
            }
            catch (KeyNotFoundException keyNotFoundException)
            {
                var notFoundMapTileSourceException =
                    new NotFoundMapTileSourceException(
                        message: "Could not find a client for the tile source, " +
                            "add one to the renderer configuration under the id of the source.",
                        innerException: keyNotFoundException,
                        data: keyNotFoundException.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(notFoundMapTileSourceException);
            }
            catch (TileClientValidationException tileClientValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    tileClientValidationException.InnerException as Xeption);
            }
            catch (Exception exception)
                when (exception is TileClientDependencyException
                    or TileClientServiceException
                    or CapabilityClientDependencyException
                    or CapabilityClientServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    exception.InnerException as Xeption);
            }
            catch (Exception exception)
            {
                var failedMapTileServiceException =
                    new FailedMapTileServiceException(
                        message: "Failed map tile service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedMapTileServiceException);
            }
        }

        private async ValueTask<MapTileValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var mapTileValidationException =
                new MapTileValidationException(
                    message: "Map tile validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapTileValidationException);

            return mapTileValidationException;
        }

        private async ValueTask<MapTileDependencyValidationException> CreateAndLogDependencyValidationExceptionAsync(
            Xeption exception)
        {
            var mapTileDependencyValidationException =
                new MapTileDependencyValidationException(
                    message: "Map tile dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapTileDependencyValidationException);

            return mapTileDependencyValidationException;
        }

        private async ValueTask<MapTileDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var mapTileDependencyException =
                new MapTileDependencyException(
                    message: "Map tile dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapTileDependencyException);

            return mapTileDependencyException;
        }

        private async ValueTask<MapTileServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var mapTileServiceException =
                new MapTileServiceException(
                    message: "Map tile service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapTileServiceException);

            return mapTileServiceException;
        }
    }
}
