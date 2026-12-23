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

        public ValueTask<MapStyle> RetrieveStyleByTypeAsync(
            MapStyleType mapStyleType,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            List<MapStyle> mapStyles = await this.webMapBroker.SelectAllStylesAsync();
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
            await this.webMapBroker.UpdateStyleOptionsAsync(mapStyleOptions, cancellationToken);
        },
        cancellationToken);
    }
}
