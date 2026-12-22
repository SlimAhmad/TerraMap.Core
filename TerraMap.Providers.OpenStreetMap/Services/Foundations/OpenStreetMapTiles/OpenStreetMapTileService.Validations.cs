// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Tiles;
using TerraMap.Providers.OpenStreetMap.Models.Services.Foundations.OpenStreetMapTiles.Exceptions;

namespace TerraMap.Providers.OpenStreetMap.Services.Foundations.OpenStreetMapTiles
{
    internal partial class OpenStreetMapTileService
    {
        private static void ValidateTileCoordinateOnRetrieve(TileCoordinate tileCoordinate)
        {
            ValidateTileCoordinateIsNotNull(tileCoordinate);
        }

        private static void ValidateTileCoordinateIsNotNull(TileCoordinate tileCoordinate)
        {
            if (tileCoordinate is null)
            {
                throw new NullOpenStreetMapTileCoordinateException(message: "Tile coordinate is null.");
            }
        }
    }
}
