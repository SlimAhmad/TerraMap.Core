// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Models.Services.Foundations.TileMemoryCaches.Exceptions;

namespace TerraMap.Core.Services.Foundations.TileMemoryCaches
{
    internal partial class TileMemoryCacheService
    {
        private static void ValidateTileOnAdd(Tile tile)
        {
            ValidateTileIsNotNull(tile);
        }

        private static void ValidateTileIsNotNull(Tile tile)
        {
            if (tile is null)
            {
                throw new NullTileMemoryCacheException(message: "Tile is null.");
            }
        }
    }
}
