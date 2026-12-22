// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Models.Services.Orchestrations.Tiles.Exceptions;
using Xeptions;

namespace TerraMap.Core.Services.Orchestrations.Tiles
{
    internal partial class TileOrchestrationService
    {
        private delegate ValueTask<Tile> ReturningTileFunction();

        private async ValueTask<Tile> TryCatch(
            ReturningTileFunction returningTileFunction)
        {
            try
            {
                return await returningTileFunction();
            }
            catch (NullTileOrchestrationException nullTileOrchestrationException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullTileOrchestrationException);
            }
        }

        private async ValueTask<TileOrchestrationValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var tileOrchestrationValidationException =
                new TileOrchestrationValidationException(
                    message: "Tile orchestration validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(tileOrchestrationValidationException);

            return tileOrchestrationValidationException;
        }
    }
}
