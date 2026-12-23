// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.JSInterop;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Blazor.Models.Brokers.WebMaps;
using TerraMap.Blazor.Models.Renderers;
using TerraMap.Blazor.Services.Orchestrations.Maps;

namespace TerraMap.Blazor
{
    /// <summary>
    /// Draws Mapbox styles, vector tiles, raster tiles and features in the browser with Mapbox GL JS.
    /// </summary>
    /// <remarks>
    /// You need a Mapbox account, and Mapbox bills it for each map that loads. Don't hide the Mapbox logo
    /// or the credits on the map, and don't use the renderer in mobile apps, because Mapbox's terms only
    /// allow its mobile SDKs there.
    /// </remarks>
    public sealed class MapboxWebMapRenderer : WebMapRenderer, IAdjustableMapRenderer
    {
        private const string BridgePath = "./_content/TerraMap.Blazor/mapbox-bridge.js";
        private const string SecretTokenPrefix = "sk.";

        /// <summary>
        /// Creates a renderer for one map.
        /// </summary>
        /// <param name="mapboxWebMapRendererConfiguration">
        /// The access token, the style and the tile clients to use.
        /// </param>
        /// <param name="jsRuntime">The JavaScript runtime that Blazor injects into the page.</param>
        /// <exception cref="ArgumentNullException">Thrown when a parameter is null.</exception>
        /// <exception cref="ArgumentException">
        /// Thrown when the access token or the library address is missing, or when the token is a secret one.
        /// </exception>
        public MapboxWebMapRenderer(
            MapboxWebMapRendererConfiguration mapboxWebMapRendererConfiguration,
            IJSRuntime jsRuntime)
            : base(
                CreateWebMapConfiguration(mapboxWebMapRendererConfiguration),
                mapboxWebMapRendererConfiguration.LoggerFactory,
                jsRuntime)
        { }

        internal MapboxWebMapRenderer(IMapOrchestrationService mapOrchestrationService)
            : base(mapOrchestrationService)
        { }

        /// <inheritdoc />
        public override string Name => "Mapbox GL JS";

        /// <inheritdoc />
        public ValueTask SetStyleOptionsAsync(
            MapStyleOptions mapStyleOptions,
            CancellationToken cancellationToken = default) =>
            ChangeStyleOptionsAsync(mapStyleOptions, cancellationToken);

        private static WebMapConfiguration CreateWebMapConfiguration(
            MapboxWebMapRendererConfiguration mapboxWebMapRendererConfiguration)
        {
            ArgumentNullException.ThrowIfNull(mapboxWebMapRendererConfiguration);
            ArgumentException.ThrowIfNullOrWhiteSpace(mapboxWebMapRendererConfiguration.AccessToken);
            ArgumentException.ThrowIfNullOrWhiteSpace(mapboxWebMapRendererConfiguration.LibraryUrl);
            ValidateAccessTokenIsNotSecret(mapboxWebMapRendererConfiguration.AccessToken);

            return new WebMapConfiguration
            {
                BridgePath = BridgePath,
                LibraryUrl = mapboxWebMapRendererConfiguration.LibraryUrl,
                AccessToken = mapboxWebMapRendererConfiguration.AccessToken,
                StyleUrl = mapboxWebMapRendererConfiguration.StyleUrl,
                StyleJson = mapboxWebMapRendererConfiguration.StyleJson,
                MapStyles = mapboxWebMapRendererConfiguration.MapStyles,
                StyleOptions = mapboxWebMapRendererConfiguration.StyleOptions,
                TerraMapClients = mapboxWebMapRendererConfiguration.TerraMapClients
            };
        }

        private static void ValidateAccessTokenIsNotSecret(string accessToken)
        {
            if (accessToken.StartsWith(SecretTokenPrefix, StringComparison.Ordinal))
            {
                throw new ArgumentException(
                    message: "The access token is secret, use a public token that starts with pk.",
                    paramName: nameof(accessToken));
            }
        }
    }
}
