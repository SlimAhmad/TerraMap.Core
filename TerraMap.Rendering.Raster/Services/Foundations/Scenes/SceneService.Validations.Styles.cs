// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes.Exceptions;

namespace TerraMap.Rendering.Raster.Services.Foundations.Scenes
{
    internal partial class SceneService
    {
        private static void ValidateSceneStyleOnModify(SceneStyle sceneStyle)
        {
            ValidateIsNotNull(sceneStyle, name: "Map style");
            ValidateIsNotNull(sceneStyle.Style, name: "Map style");
            Validate((Rule: IsInvalid(sceneStyle.Style), Parameter: nameof(MapStyle)));

            if (sceneStyle.Style.TileSourceId is null)
            {
                throw new NotSupportedSceneException(
                    message: "Only styles of raster tiles are supported by the raster renderer.");
            }

            if (sceneStyle.Style.TileSourceId is not null && sceneStyle.TileCapabilities is null)
            {
                throw new NotSupportedSceneException(
                    message: "Tiles are not supported, the client of the style has no tile provider.");
            }
        }

        private static void ValidateStyleSourceFitsSources(
            Dictionary<string, SceneSource> sceneSources,
            string tileSourceId)
        {
            if (sceneSources.TryGetValue(tileSourceId, out SceneSource maybeSceneSource)
                && maybeSceneSource.Source.Type is not MapSourceType.RasterTiles)
            {
                throw new InvalidSceneException(
                    message: $"Source {tileSourceId} has type {maybeSceneSource.Source.Type}, " +
                        "remove it before using a style with the same source id.");
            }
        }

        private static void ValidateStyleIsFound(MapStyle maybeMapStyle, MapStyleType mapStyleType)
        {
            if (maybeMapStyle is null)
            {
                throw new NotSupportedSceneException(
                    message: $"Style type {mapStyleType} is not supported, no style of the renderer has it.");
            }
        }

        private static dynamic IsInvalid(MapStyle mapStyle) => new
        {
            Condition = CountContents(mapStyle) != 1,
            Message = "Exactly one of style address, style document and tile source id is required"
        };

        private static int CountContents(MapStyle mapStyle)
        {
            string[] contents = [mapStyle.StyleUrl, mapStyle.StyleJson, mapStyle.TileSourceId];

            return Array.FindAll(contents, content => !string.IsNullOrWhiteSpace(content)).Length;
        }
    }
}
