// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Tiles;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.MapTiles.Exceptions;

namespace TerraMap.Rendering.MapLibre.Services.Foundations.MapTiles
{
    internal partial class MapTileService
    {
        private static void ValidateOnRetrieveTile(string mapSourceId, TileCoordinate tileCoordinate)
        {
            ValidateMapSourceId(mapSourceId);

            if (tileCoordinate is null)
            {
                throw new NullMapTileException(message: "Tile coordinate is null.");
            }
        }

        private static void ValidateMapSourceId(string mapSourceId)
        {
            var invalidMapTileException =
                new InvalidMapTileException(
                    message: "Map tile request is invalid, fix the errors and try again.");

            if (string.IsNullOrWhiteSpace(mapSourceId))
            {
                invalidMapTileException.UpsertDataList(
                    key: nameof(mapSourceId),
                    value: "Text is required");
            }

            invalidMapTileException.ThrowIfContainsErrors();
        }
    }
}
