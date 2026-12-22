// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Android.Runtime;
using Com.Mapbox.Bindgen;
using Com.Mapbox.Maps;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.MapLibre.Styles;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Rendering.Mapbox.Android.Brokers.Mapboxes
{
    internal partial class MapboxBroker
    {
        public async ValueTask<List<SceneFeature>> SelectFeaturesAsync(
            ScreenPoint screenPoint,
            List<string> mapLayerIds,
            CancellationToken cancellationToken = default)
        {
            var completion = new TaskCompletionSource<Expected>(TaskCreationOptions.RunContinuationsAsynchronously);
            RenderedQueryGeometry geometry = RenderedQueryGeometry.ValueOf(CreateScreenCoordinate(screenPoint));
            var options = new RenderedQueryOptions(mapLayerIds, filter: null);

            await RunAsync(
                map => map.QueryRenderedFeatures(geometry, options, new FeaturesCallback(completion)),
                cancellationToken);

            Expected features = Check(await completion.Task.WaitAsync(cancellationToken));

            IList<QueriedRenderedFeature> queriedFeatures =
                JavaList<QueriedRenderedFeature>.FromJniHandle(
                    features.Value.Handle,
                    JniHandleOwnership.DoNotTransfer);

            return queriedFeatures.Select(CreateSceneFeature)
                .ToList();
        }

        private static SceneFeature CreateSceneFeature(QueriedRenderedFeature queriedRenderedFeature)
        {
            return new SceneFeature
            {
                LayerId = queriedRenderedFeature.Layers.FirstOrDefault(),
                FeatureId = FeatureDocument.GetFeatureId(queriedRenderedFeature.QueriedFeature.Feature.ToJson())
            };
        }
    }
}
