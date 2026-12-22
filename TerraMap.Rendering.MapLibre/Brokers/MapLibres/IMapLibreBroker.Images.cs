// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.MapLibre.Brokers.MapLibres
{
    internal partial interface IMapLibreBroker
    {
        ValueTask UpdateImageAsync(SceneImage sceneImage);
    }
}
