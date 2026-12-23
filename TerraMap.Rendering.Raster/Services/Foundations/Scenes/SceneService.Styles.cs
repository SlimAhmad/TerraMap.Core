// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.Raster.Services.Foundations.Scenes
{
    internal partial class SceneService
    {
        public ValueTask ModifyStyleAsync(SceneStyle sceneStyle, CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSceneStyleOnModify(sceneStyle);
            Dictionary<string, SceneSource> sceneSources = await this.sceneBroker.SelectAllSourcesAsync();
            ValidateStyleSourceFitsSources(sceneSources, sceneStyle.Style.TileSourceId);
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
    }
}
