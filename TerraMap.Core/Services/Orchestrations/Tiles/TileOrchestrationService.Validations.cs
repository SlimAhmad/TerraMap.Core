// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Models.Services.Orchestrations.Tiles.Exceptions;

namespace TerraMap.Core.Services.Orchestrations.Tiles
{
    internal partial class TileOrchestrationService
    {
        private static void ValidateTileCoordinateIsNotNull(TileCoordinate tileCoordinate)
        {
            if (tileCoordinate is null)
            {
                throw new NullTileOrchestrationException(message: "Tile coordinate is null.");
            }
        }
    }
}
