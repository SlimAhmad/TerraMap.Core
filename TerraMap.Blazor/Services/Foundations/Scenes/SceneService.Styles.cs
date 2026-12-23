// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Blazor.Services.Foundations.Scenes
{
    internal partial class SceneService
    {
        public ValueTask ModifyStyleAsync(SceneStyle sceneStyle, CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSceneStyleOnModify(sceneStyle);
            await ValidateMapIsCreatedAsync();
            await ValidateStyleIsSupportedAsync(sceneStyle.Style);

            // The browser finishes a change that has begun, so waiting for it keeps the map and .NET in step.
            await this.webMapBroker.UpdateStyleAsync(sceneStyle, CancellationToken.None);
        },
        cancellationToken);

        public async ValueTask<MapStyle> RetrieveStyleByTypeAsync(
            MapStyleType mapStyleType,
            CancellationToken cancellationToken = default)
        {
            List<MapStyle> mapStyles = await this.webMapBroker.SelectAllStylesAsync();

            return mapStyles.Find(style => style.Type == mapStyleType);
        }
    }
}
