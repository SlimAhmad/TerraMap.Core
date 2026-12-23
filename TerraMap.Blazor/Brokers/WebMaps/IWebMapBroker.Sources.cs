// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Renderers;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Blazor.Brokers.WebMaps
{
    internal partial interface IWebMapBroker
    {
        ValueTask InsertSourceAsync(SceneSource sceneSource, CancellationToken cancellationToken = default);
        ValueTask<Dictionary<string, SceneSource>> SelectAllSourcesAsync();
        ValueTask UpdateSourceAsync(SceneSource sceneSource);
        ValueTask UpdateSourceFeaturesAsync(SceneSource sceneSource, CancellationToken cancellationToken = default);

        ValueTask UpdateFeaturesAsync(
            string mapSourceId,
            List<MapFeature> mapFeatures,
            FeatureTransition featureTransition,
            CancellationToken cancellationToken = default);

        ValueTask UpdateLineStartAsync(
            string mapSourceId,
            string mapFeatureId,
            double fraction,
            TimeSpan duration,
            CancellationToken cancellationToken = default);

        ValueTask DeleteFeaturesByIdsAsync(
            string mapSourceId,
            List<string> mapFeatureIds,
            CancellationToken cancellationToken = default);

        ValueTask DeleteSourceByIdAsync(string mapSourceId, CancellationToken cancellationToken = default);
    }
}
