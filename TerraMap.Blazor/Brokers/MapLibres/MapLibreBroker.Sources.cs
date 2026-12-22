// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.JSInterop;
using TerraMap.Rendering.MapLibre.Styles;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Blazor.Brokers.MapLibres
{
    internal partial class MapLibreBroker
    {
        private readonly ConcurrentDictionary<string, SceneSource> sceneSources =
            new ConcurrentDictionary<string, SceneSource>();

        public async ValueTask InsertSourceAsync(
            SceneSource sceneSource,
            CancellationToken cancellationToken = default)
        {
            await this.map.InvokeVoidAsync(
                "insertSource",
                cancellationToken,
                sceneSource.Source.Id,
                SourceDocument.Create(sceneSource),
                sceneSource.Source.Attribution ?? sceneSource.TileCapabilities?.Attribution);

            await UpdateSourceAsync(sceneSource);
        }

        public async ValueTask<Dictionary<string, SceneSource>> SelectAllSourcesAsync() =>
            new Dictionary<string, SceneSource>(this.sceneSources);

        public async ValueTask UpdateSourceAsync(SceneSource sceneSource) =>
            this.sceneSources[sceneSource.Source.Id] = sceneSource;

        public async ValueTask UpdateSourceFeaturesAsync(
            SceneSource sceneSource,
            CancellationToken cancellationToken = default)
        {
            await this.map.InvokeVoidAsync(
                "updateSourceFeatures",
                cancellationToken,
                sceneSource.Source.Id,
                FeatureDocument.Create(sceneSource.Source.Features));

            await UpdateSourceAsync(sceneSource);
        }

        public async ValueTask DeleteSourceByIdAsync(
            string mapSourceId,
            CancellationToken cancellationToken = default)
        {
            await this.map.InvokeVoidAsync("deleteSource", cancellationToken, mapSourceId);
            this.sceneSources.TryRemove(mapSourceId, out _);
        }
    }
}
