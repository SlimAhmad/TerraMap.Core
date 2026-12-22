// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.JSInterop;
using TerraMap.Abstractions.Maps;
using TerraMap.Blazor.Models.Brokers.MapLibres;
using TerraMap.Rendering.MapLibre.Styles;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Blazor.Brokers.MapLibres
{
    internal partial class MapLibreBroker
    {
        public async ValueTask<List<SceneFeature>> SelectFeaturesAsync(
            ScreenPoint screenPoint,
            List<string> mapLayerIds,
            CancellationToken cancellationToken = default)
        {
            WebFeature[] webFeatures = await this.map.InvokeAsync<WebFeature[]>(
                "selectFeatures",
                cancellationToken,
                screenPoint.X,
                screenPoint.Y,
                mapLayerIds);

            return webFeatures.Select(webFeature => new SceneFeature
            {
                LayerId = webFeature.LayerId,
                FeatureId = FeatureDocument.GetFeatureId(webFeature.Feature)
            }).ToList();
        }
    }
}
