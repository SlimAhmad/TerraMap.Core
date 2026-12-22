// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Tiles;
using TerraMap.Rendering.Raster.Models.Services.Foundations.RasterTiles.Exceptions;

namespace TerraMap.Rendering.Raster.Services.Foundations.RasterTiles
{
    internal partial class RasterTileService
    {
        private static void ValidateOnRetrieveTile(string mapSourceId, TileCoordinate tileCoordinate)
        {
            ValidateMapSourceId(mapSourceId);

            if (tileCoordinate is null)
            {
                throw new NullRasterTileException(message: "Tile coordinate is null.");
            }
        }

        private static void ValidateMapSourceId(string mapSourceId)
        {
            var invalidRasterTileException =
                new InvalidRasterTileException(
                    message: "Raster tile request is invalid, fix the errors and try again.");

            if (string.IsNullOrWhiteSpace(mapSourceId))
            {
                invalidRasterTileException.UpsertDataList(
                    key: nameof(mapSourceId),
                    value: "Text is required");
            }

            invalidRasterTileException.ThrowIfContainsErrors();
        }
    }
}
