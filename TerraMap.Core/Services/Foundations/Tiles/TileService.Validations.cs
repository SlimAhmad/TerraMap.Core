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
        private const int MinimumZoom = 0;
        private const int MaximumZoom = 30;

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
                throw new NullTileCoordinateException(message: "Tile coordinate is null.");
            }
        }

        private static void ValidateTileProviderIsRegistered(TileCapabilities tileCapabilities)
        {
            if (tileCapabilities is null)
            {
                throw new NotSupportedTileException(
                    message: "Tiles are not supported, no tile provider is registered.");
            }
        }

        private static void ValidateTileZoomIsSupported(
            TileCoordinate tileCoordinate,
            TileCapabilities tileCapabilities)
        {
            if (tileCoordinate.Zoom < tileCapabilities.MinimumZoom
                || tileCoordinate.Zoom > tileCapabilities.MaximumZoom)
            {
                throw new NotSupportedTileException(
                    message: $"Tile zoom {tileCoordinate.Zoom} is not supported, the provider supports " +
                        $"zoom {tileCapabilities.MinimumZoom} to {tileCapabilities.MaximumZoom}.");
            }
        }

        private static void ValidateTileExists(Tile maybeTile, TileCoordinate tileCoordinate)
        {
            if (maybeTile is null)
            {
                throw new NotFoundTileException(
                    message: $"Could not find tile at zoom {tileCoordinate.Zoom}, " +
                        $"x {tileCoordinate.X} and y {tileCoordinate.Y}.");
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
            var invalidTileCoordinateException =
                new InvalidTileCoordinateException(
                    message: "Tile coordinate is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidTileCoordinateException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidTileCoordinateException.ThrowIfContainsErrors();
        }
    }
}
