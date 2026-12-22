// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Linq;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Models.Services.Foundations.TileMemoryCaches.Exceptions;

namespace TerraMap.Core.Services.Foundations.TileMemoryCaches
{
    internal partial class TileMemoryCacheService
    {
        private static void ValidateTileOnAdd(Tile tile)
        {
            ValidateTileIsNotNull(tile);

            Validate(
                (Rule: IsInvalid(tile.Coordinate), Parameter: nameof(Tile.Coordinate)),
                (Rule: IsInvalid(tile.Content), Parameter: nameof(Tile.Content)));
        }

        private static void ValidateTileIsNotNull(Tile tile)
        {
            if (tile is null)
            {
                throw new NullTileMemoryCacheException(message: "Tile is null.");
            }
        }

        private static void ValidateTileCoordinateIsNotNull(TileCoordinate tileCoordinate)
        {
            if (tileCoordinate is null)
            {
                throw new NullTileMemoryCacheException(message: "Tile coordinate is null.");
            }
        }

        private static dynamic IsInvalid(TileCoordinate tileCoordinate) => new
        {
            Condition = tileCoordinate is null,
            Message = "Value is required"
        };

        private static dynamic IsInvalid(byte[] content) => new
        {
            Condition = content is null || content.Any() is false,
            Message = "Value is required"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidTileMemoryCacheException =
                new InvalidTileMemoryCacheException(
                    message: "Tile is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidTileMemoryCacheException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidTileMemoryCacheException.ThrowIfContainsErrors();
        }
    }
}
