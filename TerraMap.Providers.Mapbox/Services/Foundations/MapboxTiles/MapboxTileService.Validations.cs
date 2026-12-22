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
        private const int MinimumZoom = 0;
        private const int MaximumZoom = 22;

        private static void ValidateTileCoordinateOnRetrieve(TileCoordinate tileCoordinate)
        {
            ValidateTileCoordinateIsNotNull(tileCoordinate);

            Validate(
                (Rule: IsInvalidZoom(tileCoordinate.Zoom), Parameter: nameof(TileCoordinate.Zoom)));

            Validate(
                (Rule: IsOutsideTileMatrix(tileCoordinate.X, tileCoordinate.Zoom),
                Parameter: nameof(TileCoordinate.X)),

                (Rule: IsOutsideTileMatrix(tileCoordinate.Y, tileCoordinate.Zoom),
                Parameter: nameof(TileCoordinate.Y)));
        }

        private static void ValidateTileCoordinateIsNotNull(TileCoordinate tileCoordinate)
        {
            if (tileCoordinate is null)
            {
                throw new NullMapboxTileCoordinateException(message: "Tile coordinate is null.");
            }
        }

        private static dynamic IsInvalidZoom(int zoom) => new
        {
            Condition = zoom < MinimumZoom || zoom > MaximumZoom,
            Message = $"Value must be between {MinimumZoom} and {MaximumZoom}"
        };

        private static dynamic IsOutsideTileMatrix(long index, int zoom) => new
        {
            Condition = index < 0 || index >= 1L << zoom,
            Message = $"Value must be between 0 and {(1L << zoom) - 1}"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidMapboxTileCoordinateException =
                new InvalidMapboxTileCoordinateException(
                    message: "Tile coordinate is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidMapboxTileCoordinateException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidMapboxTileCoordinateException.ThrowIfContainsErrors();
        }
    }
}
