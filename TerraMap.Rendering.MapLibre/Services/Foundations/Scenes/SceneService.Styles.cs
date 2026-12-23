// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Rendering.MapLibre.Services.Foundations.Scenes
{
    internal partial class SceneService
    {
        public ValueTask ModifyStyleAsync(SceneStyle sceneStyle, CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSceneStyleOnModify(sceneStyle);
            await ValidateMapIsCreatedAsync();
            SceneStyle currentSceneStyle = await this.mapLibreBroker.SelectStyleAsync();
            Dictionary<string, SceneSource> sceneSources = await this.mapLibreBroker.SelectAllSourcesAsync();
            List<MapLayer> mapLayers = await this.mapLibreBroker.SelectAllLayersAsync();
            List<SceneImage> sceneImages = await this.mapLibreBroker.SelectAllImagesAsync();

            try
            {
                await ReplaceStyleAsync(sceneStyle, sceneSources, mapLayers, sceneImages);
            }
            catch (Exception)
            {
                await ReplaceStyleAsync(currentSceneStyle, sceneSources, mapLayers, sceneImages);

                throw;
            }
        },
        cancellationToken);

        public ValueTask<MapStyle> RetrieveStyleByTypeAsync(
            MapStyleType mapStyleType,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            List<MapStyle> mapStyles = await this.mapLibreBroker.SelectAllStylesAsync();
            MapStyle maybeMapStyle = mapStyles?.Find(style => style.Type == mapStyleType);
            ValidateStyleIsFound(maybeMapStyle, mapStyleType);

            return maybeMapStyle;
        },
        cancellationToken);

        // A new style takes everything off the map, so the parts of the app are put back afterwards.
        private async ValueTask ReplaceStyleAsync(
            SceneStyle sceneStyle,
            Dictionary<string, SceneSource> sceneSources,
            List<MapLayer> mapLayers,
            List<SceneImage> sceneImages)
        {
            await this.mapLibreBroker.UpdateStyleAsync(sceneStyle);

            foreach (SceneImage sceneImage in sceneImages)
            {
                await this.mapLibreBroker.UpdateImageAsync(sceneImage);
            }

            foreach (SceneSource sceneSource in sceneSources.Values)
            {
                await this.mapLibreBroker.InsertSourceAsync(sceneSource);
            }

            foreach (MapLayer mapLayer in mapLayers.Order(Comparer<MapLayer>.Create(CompareLayers)))
            {
                await this.mapLibreBroker.InsertLayerAsync(mapLayer, nextMapLayerId: null);
            }
        }
    }
}
