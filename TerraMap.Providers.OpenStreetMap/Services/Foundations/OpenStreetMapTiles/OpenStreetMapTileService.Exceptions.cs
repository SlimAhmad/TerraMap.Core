// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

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
            ReturningTileFunction returningTileFunction)
        {
            try
            {
                return await returningTileFunction();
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
    }
}
