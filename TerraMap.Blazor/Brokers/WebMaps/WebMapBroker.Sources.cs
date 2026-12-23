// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.JSInterop;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Renderers;
using TerraMap.Rendering.MapLibre.Styles;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Blazor.Brokers.WebMaps
{
    internal partial class WebMapBroker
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

        public ValueTask UpdateFeaturesAsync(
            string mapSourceId,
            List<MapFeature> mapFeatures,
            FeatureTransition featureTransition,
            CancellationToken cancellationToken = default)
        {
            return this.map.InvokeVoidAsync(
                "updateFeatures",
                cancellationToken,
                mapSourceId,
                FeatureDocument.Create(mapFeatures),
                featureTransition.Duration.TotalMilliseconds,
                featureTransition.RotationPropertyName);
        }

        public ValueTask UpdateLineStartAsync(
            string mapSourceId,
            string mapFeatureId,
            double fraction,
            TimeSpan duration,
            CancellationToken cancellationToken = default)
        {
            return this.map.InvokeVoidAsync(
                "updateLineStart",
                cancellationToken,
                mapSourceId,
                mapFeatureId,
                fraction,
                duration.TotalMilliseconds);
        }

        public ValueTask DeleteFeaturesByIdsAsync(
            string mapSourceId,
            List<string> mapFeatureIds,
            CancellationToken cancellationToken = default)
        {
            return this.map.InvokeVoidAsync("deleteFeatures", cancellationToken, mapSourceId, mapFeatureIds);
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
