// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.MapLibre.Brokers.MapLibres
{
    internal partial interface IMapLibreBroker
    {
        ValueTask InsertSourceAsync(SceneSource sceneSource);
        ValueTask<Dictionary<string, SceneSource>> SelectAllSourcesAsync();
        ValueTask<List<string>> SelectStyleAttributionsAsync();
        ValueTask UpdateSourceAsync(SceneSource sceneSource);
        ValueTask UpdateSourceFeaturesAsync(SceneSource sceneSource);
        ValueTask DeleteSourceByIdAsync(string mapSourceId);
    }
}
