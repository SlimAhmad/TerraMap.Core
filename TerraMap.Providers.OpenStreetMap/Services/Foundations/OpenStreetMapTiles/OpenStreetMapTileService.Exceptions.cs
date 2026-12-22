// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Net;
using System.Net.Http;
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
            catch (HttpRequestException httpRequestException)
                when (httpRequestException.StatusCode is HttpStatusCode.NotFound)
            {
                // A server without a tile at this address isn't an error, for example out at sea.
                return null;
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
