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
using TerraMap.Rendering.Raster.Models.Services.Foundations.RasterTiles.Exceptions;
using Xeptions;

namespace TerraMap.Rendering.Raster.Services.Foundations.RasterTiles
{
    internal partial class RasterTileService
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

                var timeoutRasterTileException =
                    new TimeoutRasterTileException(
                        message: "Failed raster tile timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutRasterTileException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullRasterTileException nullRasterTileException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullRasterTileException);
            }
            catch (InvalidRasterTileException invalidRasterTileException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidRasterTileException);
            }
            catch (KeyNotFoundException keyNotFoundException)
            {
                var notFoundRasterTileSourceException =
                    new NotFoundRasterTileSourceException(
                        message: "Could not find a client for the raster source, " +
                            "add one to the renderer configuration under the id of the source.",
                        innerException: keyNotFoundException,
                        data: keyNotFoundException.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(notFoundRasterTileSourceException);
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
                var failedRasterTileServiceException =
                    new FailedRasterTileServiceException(
                        message: "Failed raster tile service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedRasterTileServiceException);
            }
        }

        private async ValueTask<RasterTileValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var rasterTileValidationException =
                new RasterTileValidationException(
                    message: "Raster tile validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(rasterTileValidationException);

            return rasterTileValidationException;
        }

        private async ValueTask<RasterTileDependencyValidationException> CreateAndLogDependencyValidationExceptionAsync(
            Xeption exception)
        {
            var rasterTileDependencyValidationException =
                new RasterTileDependencyValidationException(
                    message: "Raster tile dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(rasterTileDependencyValidationException);

            return rasterTileDependencyValidationException;
        }

        private async ValueTask<RasterTileDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var rasterTileDependencyException =
                new RasterTileDependencyException(
                    message: "Raster tile dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(rasterTileDependencyException);

            return rasterTileDependencyException;
        }

        private async ValueTask<RasterTileServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var rasterTileServiceException =
                new RasterTileServiceException(
                    message: "Raster tile service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(rasterTileServiceException);

            return rasterTileServiceException;
        }
    }
}
