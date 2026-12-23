// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.Raster.Brokers.Scenes
{
    internal interface ISceneBroker
    {
        ValueTask UpdateStateAsync(MapState mapState);
        ValueTask<MapState> SelectStateAsync();
        ValueTask<List<MapStyle>> SelectAllStylesAsync();
        ValueTask UpdateStyleAsync(SceneStyle sceneStyle);
        ValueTask<SceneStyle> SelectStyleAsync();
        ValueTask UpsertSourceAsync(SceneSource sceneSource);
        ValueTask<Dictionary<string, SceneSource>> SelectAllSourcesAsync();
        ValueTask DeleteSourceByIdAsync(string mapSourceId);
        ValueTask UpsertLayerAsync(MapLayer mapLayer);
        ValueTask<List<MapLayer>> SelectAllLayersAsync();
        ValueTask DeleteLayerByIdAsync(string mapLayerId);
    }
}
