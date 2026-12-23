// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.Raster.Services.Foundations.Scenes
{
    internal partial class SceneService
    {
        private const string StylePartId = "terramap-style";

        public ValueTask ModifyStyleAsync(SceneStyle sceneStyle, CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSceneStyleOnModify(sceneStyle);
            await this.sceneBroker.UpdateStyleAsync(sceneStyle);
        },
        cancellationToken);

        public ValueTask<MapStyle> RetrieveStyleByTypeAsync(
            MapStyleType mapStyleType,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            List<MapStyle> mapStyles = await this.sceneBroker.SelectAllStylesAsync();
            MapStyle maybeMapStyle = mapStyles?.Find(style => style.Type == mapStyleType);
            ValidateStyleIsFound(maybeMapStyle, mapStyleType);

            return maybeMapStyle;
        },
        cancellationToken);

        // The source of the style has a key of its own, so it never replaces a source of the app.
        private static SceneSource CreateStyleSource(SceneStyle sceneStyle)
        {
            return new SceneSource
            {
                Source = new MapSource
                {
                    Id = sceneStyle.Style.TileSourceId,
                    Type = MapSourceType.RasterTiles
                },

                TileCapabilities = sceneStyle.TileCapabilities
            };
        }

        private static MapLayer CreateStyleLayer()
        {
            return new MapLayer
            {
                Id = StylePartId,
                SourceId = StylePartId,
                Type = MapLayerType.Raster,
                IsVisible = true
            };
        }
    }
}
