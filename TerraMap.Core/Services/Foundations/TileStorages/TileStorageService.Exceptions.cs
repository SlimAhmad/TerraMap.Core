// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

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
            ReturningTileFunction returningTileFunction)
        {
            try
            {
                return await returningTileFunction();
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
    }
}
