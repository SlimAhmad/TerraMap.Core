// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Rendering.Mapbox.Models.Brokers.Mapboxes;
using TerraMap.Rendering.Mapbox.Models.Renderers;

namespace TerraMap.Rendering.Mapbox
{
    public abstract partial class MapboxMapRenderer
    {
        private static void ValidateConfiguration(MapboxMapRendererConfiguration mapboxMapRendererConfiguration)
        { }

        private static MapboxConfiguration CreateMapboxConfiguration(
            MapboxMapRendererConfiguration mapboxMapRendererConfiguration)
        {
            return new MapboxConfiguration
            {
                AccessToken = mapboxMapRendererConfiguration.AccessToken,
                StyleUrl = mapboxMapRendererConfiguration.StyleUrl,
                StyleJson = mapboxMapRendererConfiguration.StyleJson,
                TerraMapClients = mapboxMapRendererConfiguration.TerraMapClients
            };
        }
    }
}
