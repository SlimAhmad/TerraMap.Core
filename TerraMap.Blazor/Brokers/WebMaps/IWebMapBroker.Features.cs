// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Blazor.Brokers.WebMaps
{
    internal partial interface IWebMapBroker
    {
        ValueTask<List<SceneFeature>> SelectFeaturesAsync(
            ScreenPoint screenPoint,
            List<string> mapLayerIds,
            CancellationToken cancellationToken = default);

        ValueTask UpdateFollowedFeatureAsync(
            string mapSourceId,
            string mapFeatureId,
            FeatureCamera featureCamera,
            CancellationToken cancellationToken = default);

        ValueTask DeleteFollowedFeatureAsync(CancellationToken cancellationToken = default);
    }
}
