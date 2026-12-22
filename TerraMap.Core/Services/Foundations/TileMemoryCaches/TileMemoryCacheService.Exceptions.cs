// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Models.Services.Foundations.TileMemoryCaches.Exceptions;
using Xeptions;

namespace TerraMap.Core.Services.Foundations.TileMemoryCaches
{
    internal partial class TileMemoryCacheService
    {
        private delegate ValueTask<Tile> ReturningTileFunction();

        private async ValueTask<Tile> TryCatch(
            ReturningTileFunction returningTileFunction)
        {
            try
            {
                return await returningTileFunction();
            }
            catch (NullTileMemoryCacheException nullTileMemoryCacheException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullTileMemoryCacheException);
            }
            catch (InvalidTileMemoryCacheException invalidTileMemoryCacheException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidTileMemoryCacheException);
            }
        }

        private async ValueTask<TileMemoryCacheValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var tileMemoryCacheValidationException =
                new TileMemoryCacheValidationException(
                    message: "Tile memory cache validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(tileMemoryCacheValidationException);

            return tileMemoryCacheValidationException;
        }
    }
}
