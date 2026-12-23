// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Rendering.Mapbox.Services.Foundations.Scenes
{
    internal partial class SceneService
    {
        public ValueTask ModifyStyleAsync(SceneStyle sceneStyle, CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSceneStyleOnModify(sceneStyle);
            await ValidateMapIsCreatedAsync();
            SceneStyle currentSceneStyle = await this.mapboxBroker.SelectStyleAsync();
            Dictionary<string, SceneSource> sceneSources = await this.mapboxBroker.SelectAllSourcesAsync();
            List<MapLayer> mapLayers = await this.mapboxBroker.SelectAllLayersAsync();
            List<MapImage> mapImages = await this.mapboxBroker.SelectAllImagesAsync();

            try
            {
                await ReplaceStyleAsync(sceneStyle, sceneSources, mapLayers, mapImages, cancellationToken);
            }
            catch (Exception)
            {
                await ReplaceStyleAsync(currentSceneStyle, sceneSources, mapLayers, mapImages, CancellationToken.None);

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
            List<MapStyle> mapStyles = await this.mapboxBroker.SelectAllStylesAsync();
            MapStyle maybeMapStyle = mapStyles?.Find(style => style.Type == mapStyleType);
            ValidateStyleIsFound(maybeMapStyle, mapStyleType);

            return maybeMapStyle;
        },
        cancellationToken);

        public ValueTask ModifyStyleOptionsAsync(
            MapStyleOptions mapStyleOptions,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateMapStyleOptionsOnModify(mapStyleOptions);
            await ValidateMapIsCreatedAsync();
            await this.mapboxBroker.UpdateStyleOptionsAsync(mapStyleOptions, cancellationToken);
        },
        cancellationToken);

        // A new style takes everything off the map, so the parts of the app are put back afterwards.
        private async ValueTask ReplaceStyleAsync(
            SceneStyle sceneStyle,
            Dictionary<string, SceneSource> sceneSources,
            List<MapLayer> mapLayers,
            List<MapImage> mapImages,
            CancellationToken cancellationToken)
        {
            await this.mapboxBroker.UpdateStyleAsync(sceneStyle, cancellationToken);

            foreach (MapImage mapImage in mapImages)
            {
                await this.mapboxBroker.UpdateImageAsync(mapImage, cancellationToken);
            }

            foreach (SceneSource sceneSource in sceneSources.Values)
            {
                await this.mapboxBroker.InsertSourceAsync(sceneSource, cancellationToken);
            }

            foreach (MapLayer mapLayer in mapLayers.Order(Comparer<MapLayer>.Create(CompareLayers)))
            {
                await this.mapboxBroker.InsertLayerAsync(mapLayer, nextMapLayerId: null, cancellationToken);
            }
        }
    }
}
