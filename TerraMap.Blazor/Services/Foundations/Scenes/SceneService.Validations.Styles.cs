// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using TerraMap.Abstractions.Maps;
using TerraMap.Blazor.Models.Services.Foundations.Scenes.Exceptions;
using TerraMap.Rendering.MapLibre.Styles;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Blazor.Services.Foundations.Scenes
{
    internal partial class SceneService
    {
        private static void ValidateSceneStyleOnModify(SceneStyle sceneStyle)
        {
            ValidateIsNotNull(sceneStyle, name: "Map style");
            ValidateIsNotNull(sceneStyle.Style, name: "Map style");
            Validate((Rule: IsInvalid(sceneStyle.Style), Parameter: nameof(MapStyle)));

            if (sceneStyle.Style.TileSourceId is not null && sceneStyle.TileCapabilities is null)
            {
                throw new NotSupportedSceneException(
                    message: "Tiles are not supported, the client of the style has no tile provider.");
            }
        }

        private async ValueTask ValidateStyleIsSupportedAsync(MapStyle mapStyle)
        {
            if (IsMapboxStyle(mapStyle)
                && await this.webMapBroker.SelectIsMapboxStyleSupportedAsync() is false)
            {
                throw new NotSupportedSceneException(
                    message: "Mapbox styles are not supported by MapLibre, use a Mapbox renderer.");
            }
        }

        private static bool IsMapboxStyle(MapStyle mapStyle) =>
            mapStyle.StyleUrl?.StartsWith(MapboxStyles.Scheme, StringComparison.OrdinalIgnoreCase) is true;

        private static void ValidateMapStyleOptionsOnModify(MapStyleOptions mapStyleOptions)
        {
            ValidateIsNotNull(mapStyleOptions, name: "Map style options");
            Validate((Rule: IsInvalid(mapStyleOptions.Light), Parameter: nameof(MapStyleOptions.Light)));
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
