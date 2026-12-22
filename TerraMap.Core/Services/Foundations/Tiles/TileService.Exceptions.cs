// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Tiles;
using TerraMap.Abstractions.Tiles.Exceptions;
using TerraMap.Core.Models.Services.Foundations.Tiles.Exceptions;
using Xeptions;

namespace TerraMap.Core.Services.Foundations.Tiles
{
    internal partial class TileService
    {
        private delegate ValueTask<TileCapabilities> ReturningTileCapabilitiesFunction();
        private delegate ValueTask<Tile> ReturningTileFunction();

        private async ValueTask<TileCapabilities> TryCatch(
            ReturningTileCapabilitiesFunction returningTileCapabilitiesFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningTileCapabilitiesFunction();
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested is false)
            {
                var timeoutException =
                    new TimeoutException("The dependency operation timed out.");

                var timeoutTileException =
                    new TimeoutTileException(
                        message: "Failed tile timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutTileException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NotSupportedTileException notSupportedTileException)
            {
                throw await CreateAndLogValidationExceptionAsync(notSupportedTileException);
            }
            catch (Exception exception)
            {
                var failedTileServiceException =
                    new FailedTileServiceException(
                        message: "Failed tile service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedTileServiceException);
            }
        }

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

                var timeoutTileException =
                    new TimeoutTileException(
                        message: "Failed tile timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutTileException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullTileCoordinateException nullTileCoordinateException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullTileCoordinateException);
            }
            catch (InvalidTileCoordinateException invalidTileCoordinateException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidTileCoordinateException);
            }
            catch (NotSupportedTileException notSupportedTileException)
            {
                throw await CreateAndLogValidationExceptionAsync(notSupportedTileException);
            }
            catch (NotFoundTileException notFoundTileException)
            {
                throw await CreateAndLogValidationExceptionAsync(notFoundTileException);
            }
            catch (Exception exception)
                when (exception is ITileProviderValidationException)
            {
                var rejectedTileException =
                    new RejectedTileException(
                        message: "Tile request was rejected by the provider, fix the errors and try again.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(rejectedTileException);
            }
            catch (Exception exception)
                when (exception is ITileProviderDependencyException or ITileProviderServiceException)
            {
                var failedTileDependencyException =
                    new FailedTileDependencyException(
                        message: "Failed tile dependency error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogDependencyExceptionAsync(failedTileDependencyException);
            }
            catch (Exception exception)
            {
                var failedTileServiceException =
                    new FailedTileServiceException(
                        message: "Failed tile service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedTileServiceException);
            }
        }

        private async ValueTask<TileValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var tileValidationException =
                new TileValidationException(
                    message: "Tile validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(tileValidationException);

            return tileValidationException;
        }

        private async ValueTask<TileDependencyValidationException> CreateAndLogDependencyValidationExceptionAsync(
            Xeption exception)
        {
            var tileDependencyValidationException =
                new TileDependencyValidationException(
                    message: "Tile dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(tileDependencyValidationException);

            return tileDependencyValidationException;
        }

        private async ValueTask<TileDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var tileDependencyException =
                new TileDependencyException(
                    message: "Tile dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(tileDependencyException);

            return tileDependencyException;
        }

        private async ValueTask<TileServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var tileServiceException =
                new TileServiceException(
                    message: "Tile service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(tileServiceException);

            return tileServiceException;
        }
    }
}
