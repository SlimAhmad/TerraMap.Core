// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Configurations;

namespace TerraMap.Providers.Mapbox.Brokers.Mapboxes
{
    internal sealed class MapboxBroker : IMapboxBroker, IDisposable
    {
        private readonly HttpClient httpClient;
        private readonly string tileUrlTemplate;

        public MapboxBroker(MapboxConfiguration mapboxConfiguration)
        {
            var httpClientHandler = new HttpClientHandler();
            httpClientHandler.AutomaticDecompression = DecompressionMethods.All;
            this.httpClient = new HttpClient(httpClientHandler);
            this.httpClient.Timeout = mapboxConfiguration.Timeout;
            this.tileUrlTemplate = CreateTileUrlTemplate(mapboxConfiguration);
        }

        public async ValueTask<MapboxTile> GetTileAsync(
            int zoom,
            long x,
            long y,
            CancellationToken cancellationToken = default)
        {
            string tileUrl = CreateTileUrl(zoom, x, y);

            using HttpResponseMessage httpResponseMessage =
                await this.httpClient.GetAsync(tileUrl, cancellationToken);

            httpResponseMessage.EnsureSuccessStatusCode();
            CacheControlHeaderValue cacheControl = httpResponseMessage.Headers.CacheControl;

            return new MapboxTile
            {
                Content = await httpResponseMessage.Content.ReadAsByteArrayAsync(cancellationToken),
                ContentType = httpResponseMessage.Content.Headers.ContentType?.MediaType,
                EntityTag = httpResponseMessage.Headers.ETag?.ToString(),
                IsCachingForbidden = cacheControl is { NoStore: true } or { NoCache: true },
                MaximumAge = cacheControl?.MaxAge,
                Age = httpResponseMessage.Headers.Age,
                ExpiresDate = httpResponseMessage.Content.Headers.Expires
            };
        }

        public void Dispose() =>
            this.httpClient.Dispose();

        private static string CreateTileUrlTemplate(MapboxConfiguration mapboxConfiguration)
        {
            string baseUrl = mapboxConfiguration.BaseUrl.TrimEnd('/');
            string styleOwner = Uri.EscapeDataString(mapboxConfiguration.StyleOwner);
            string styleId = Uri.EscapeDataString(mapboxConfiguration.StyleId);
            string density = mapboxConfiguration.IsHighDensity ? "@2x" : string.Empty;
            string accessToken = Uri.EscapeDataString(mapboxConfiguration.AccessToken);

            return $"{baseUrl}/styles/v1/{styleOwner}/{styleId}/tiles/{mapboxConfiguration.TileSize}" +
                $"/{{z}}/{{x}}/{{y}}{density}?access_token={accessToken}";
        }

        private string CreateTileUrl(int zoom, long x, long y)
        {
            return this.tileUrlTemplate
                .Replace("{z}", zoom.ToString(CultureInfo.InvariantCulture))
                    .Replace("{x}", x.ToString(CultureInfo.InvariantCulture))
                        .Replace("{y}", y.ToString(CultureInfo.InvariantCulture));
        }
    }
}
