// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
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
    }
}
