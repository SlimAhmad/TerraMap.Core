// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using SkiaSharp;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Tiles;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Surfaces;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Surfaces.Exceptions;

namespace TerraMap.Rendering.Raster.Services.Foundations.Surfaces
{
    internal partial class SurfaceService
    {
        private static void ValidateMapImageOnAddOrModify(MapImage mapImage)
        {
            ValidateIsNotNull(mapImage, name: "Map image");

            Validate(
                (Rule: IsInvalid(mapImage.Id), Parameter: nameof(MapImage.Id)),
                (Rule: IsInvalid(mapImage.Content), Parameter: nameof(MapImage.Content)),
                (Rule: IsNotPositive(mapImage.PixelRatio), Parameter: nameof(MapImage.PixelRatio)));
        }

        private static void ValidateTileOnModify(TileImage tileImage, Tile tile)
        {
            ValidateTileImageIsNotNull(tileImage);
            ValidateIsNotNull(tile, name: "Tile");
            Validate((Rule: IsInvalid(tile.Content), Parameter: nameof(Tile.Content)));
        }

        private static void ValidateSceneOnDraw(SKCanvas canvas, Scene scene)
        {
            ValidateIsNotNull(canvas, name: "Canvas");
            ValidateSceneIsNotNull(scene);
        }

        private static void ValidateSceneIsNotNull(Scene scene) =>
            ValidateIsNotNull(scene, name: "Scene");

        private static void ValidateTileImageIsNotNull(TileImage tileImage) =>
            ValidateIsNotNull(tileImage, name: "Tile image");

        private static void ValidateIsNotNull(object value, string name)
        {
            if (value is null)
            {
                throw new NullSurfaceException(message: $"{name} is null.");
            }
        }

        private static void ValidateImageIsDecoded(SKImage maybeImage, string name)
        {
            if (maybeImage is null)
            {
                throw new InvalidSurfaceException(
                    message: $"{name} is not an image that can be decoded, such as PNG, JPEG or WebP.");
            }
        }

        private static dynamic IsInvalid(string text) => new
        {
            Condition = string.IsNullOrWhiteSpace(text),
            Message = "Text is required"
        };

        private static dynamic IsInvalid(byte[] content) => new
        {
            Condition = content is null || content.Length == 0,
            Message = "Content is required"
        };

        private static dynamic IsNotPositive(double number) => new
        {
            Condition = double.IsFinite(number) is false || number <= 0,
            Message = "Value must be more than 0"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidSurfaceException =
                new InvalidSurfaceException(
                    message: "Surface is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidSurfaceException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidSurfaceException.ThrowIfContainsErrors();
        }
    }
}
