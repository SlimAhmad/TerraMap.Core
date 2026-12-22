// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Models.Services.Foundations.Tiles.Exceptions;

namespace TerraMap.Core.Services.Foundations.Tiles
{
    internal partial class TileService
    {
        private static void ValidateTileCoordinateOnRetrieve(TileCoordinate tileCoordinate)
        {
            ValidateTileCoordinateIsNotNull(tileCoordinate);
        }

        private static void ValidateTileCoordinateIsNotNull(TileCoordinate tileCoordinate)
        {
            if (tileCoordinate is null)
            {
                throw new NullTileCoordinateException(message: "Tile coordinate is null.");
            }
        }
    }
}
