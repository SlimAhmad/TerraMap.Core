// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Tiles;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxTiles.Exceptions;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxTiles
{
    internal partial class MapboxTileService
    {
        private static void ValidateTileCoordinateOnRetrieve(TileCoordinate tileCoordinate)
        {
            ValidateTileCoordinateIsNotNull(tileCoordinate);
        }

        private static void ValidateTileCoordinateIsNotNull(TileCoordinate tileCoordinate)
        {
            if (tileCoordinate is null)
            {
                throw new NullMapboxTileCoordinateException(message: "Tile coordinate is null.");
            }
        }
    }
}
