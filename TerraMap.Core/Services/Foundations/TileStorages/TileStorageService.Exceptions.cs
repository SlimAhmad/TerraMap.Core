// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Models.Services.Foundations.TileStorages.Exceptions;
using Xeptions;

namespace TerraMap.Core.Services.Foundations.TileStorages
{
    internal partial class TileStorageService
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

                var timeoutTileStorageException =
                    new TimeoutTileStorageException(
                        message: "Failed tile storage timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutTileStorageException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullTileStorageException nullTileStorageException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullTileStorageException);
            }
            catch (InvalidTileStorageException invalidTileStorageException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidTileStorageException);
            }
            catch (SqliteException sqliteException)
            {
                var failedTileStorageDependencyException =
                    new FailedTileStorageDependencyException(
                        message: "Failed tile storage dependency error occurred, contact support.",
                        innerException: sqliteException,
                        data: sqliteException.Data);

                throw await CreateAndLogCriticalDependencyExceptionAsync(
                    failedTileStorageDependencyException);
            }
            catch (Exception exception)
            {
                var failedTileStorageServiceException =
                    new FailedTileStorageServiceException(
                        message: "Failed tile storage service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedTileStorageServiceException);
            }
        }

        private async ValueTask<TileStorageValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var tileStorageValidationException =
                new TileStorageValidationException(
                    message: "Tile storage validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(tileStorageValidationException);

            return tileStorageValidationException;
        }

        private async ValueTask<TileStorageDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
            Xeption exception)
        {
            var tileStorageDependencyException =
                new TileStorageDependencyException(
                    message: "Tile storage dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogCriticalAsync(tileStorageDependencyException);

            return tileStorageDependencyException;
        }

        private async ValueTask<TileStorageDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var tileStorageDependencyException =
                new TileStorageDependencyException(
                    message: "Tile storage dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(tileStorageDependencyException);

            return tileStorageDependencyException;
        }

        private async ValueTask<TileStorageServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var tileStorageServiceException =
                new TileStorageServiceException(
                    message: "Tile storage service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(tileStorageServiceException);

            return tileStorageServiceException;
        }
    }
}
