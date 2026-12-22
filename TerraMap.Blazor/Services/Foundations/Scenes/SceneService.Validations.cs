// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Blazor.Models.Services.Foundations.Scenes.Exceptions;
using TerraMap.Rendering.MapLibre.Styles;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Blazor.Services.Foundations.Scenes
{
    internal partial class SceneService
    {
        private static void ValidateMapElement(ElementReference mapElement)
        {
            if (string.IsNullOrWhiteSpace(mapElement.Id))
            {
                throw new NullSceneException(message: "Map element is null.");
            }
        }

        private static void ValidateIsNotNull(object value, string name)
        {
            if (value is null)
            {
                throw new NullSceneException(message: $"{name} is null.");
            }
        }
    }
}
