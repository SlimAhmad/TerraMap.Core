// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Models.Services.Foundations.TileStorages.Exceptions;

namespace TerraMap.Core.Services.Foundations.TileStorages
{
    internal partial class TileStorageService
    {
        private static void ValidateTileOnAdd(Tile tile)
        {
            ValidateTileIsNotNull(tile);
        }

        private static void ValidateTileIsNotNull(Tile tile)
        {
            if (tile is null)
            {
                throw new NullTileStorageException(message: "Tile is null.");
            }
        }
    }
}
