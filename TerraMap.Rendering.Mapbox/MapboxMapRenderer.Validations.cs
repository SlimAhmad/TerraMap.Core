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
        private const string SecretTokenPrefix = "sk.";

        private static void ValidateConfiguration(MapboxMapRendererConfiguration mapboxMapRendererConfiguration)
        {
            ArgumentNullException.ThrowIfNull(mapboxMapRendererConfiguration);
            string accessToken = mapboxMapRendererConfiguration.AccessToken;
            ArgumentException.ThrowIfNullOrWhiteSpace(accessToken);

            if (accessToken.StartsWith(SecretTokenPrefix, StringComparison.Ordinal))
            {
                throw new ArgumentException(
                    message: "The access token is secret, use a public token that starts with pk.",
                    paramName: nameof(accessToken));
            }
        }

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
