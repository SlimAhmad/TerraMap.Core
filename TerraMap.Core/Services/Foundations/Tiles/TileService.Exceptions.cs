// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Models.Services.Foundations.Tiles.Exceptions;
using Xeptions;

namespace TerraMap.Core.Services.Foundations.Tiles
{
    internal partial class TileService
    {
        private delegate ValueTask<Tile> ReturningTileFunction();

        private async ValueTask<Tile> TryCatch(
            ReturningTileFunction returningTileFunction)
        {
            try
            {
                return await returningTileFunction();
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
    }
}
