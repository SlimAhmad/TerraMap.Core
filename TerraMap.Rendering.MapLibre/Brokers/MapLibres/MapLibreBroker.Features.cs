// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes;
using TerraMap.Rendering.MapLibre.Styles;
using TerraMap.Rendering.Skia.Models.Renderers;
using Native = Maplibre.NativeFfi;

namespace TerraMap.Rendering.MapLibre.Brokers.MapLibres
{
    internal partial class MapLibreBroker
    {
        public async ValueTask<List<SceneFeature>> SelectFeaturesAsync(
            ScreenPoint screenPoint,
            List<string> mapLayerIds)
        {
            Native.RenderedFeature[] renderedFeatures = await this.map.QueryRenderedFeaturesAsync(
                new Native.RenderedQueryGeometry.Point(new Native.ScreenPoint(screenPoint.X, screenPoint.Y)),
                new Native.RenderedFeatureQueryOptions { LayerIds = mapLayerIds.ToImmutableArray() });

            return renderedFeatures.Select(renderedFeature => new SceneFeature
            {
                LayerId = renderedFeature.LayerId,
                FeatureId = FeatureDocument.GetFeatureId(renderedFeature.Feature)
            }).ToList();
        }
    }
}
