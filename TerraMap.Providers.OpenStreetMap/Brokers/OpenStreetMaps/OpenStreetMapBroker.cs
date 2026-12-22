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
using TerraMap.Providers.OpenStreetMap.Models.Brokers.OpenStreetMaps;
using TerraMap.Providers.OpenStreetMap.Models.Configurations;

namespace TerraMap.Providers.OpenStreetMap.Brokers.OpenStreetMaps
{
    internal sealed class OpenStreetMapBroker : IOpenStreetMapBroker, IDisposable
    {
        private readonly HttpClient httpClient;
        private readonly string tileUrlTemplate;

        public OpenStreetMapBroker(OpenStreetMapConfiguration openStreetMapConfiguration)
        {
            var httpClientHandler = new HttpClientHandler();
            httpClientHandler.AutomaticDecompression = DecompressionMethods.All;
            this.httpClient = new HttpClient(httpClientHandler);
            this.httpClient.Timeout = openStreetMapConfiguration.Timeout;

            this.httpClient.DefaultRequestHeaders.TryAddWithoutValidation(
                name: "User-Agent",
                value: openStreetMapConfiguration.UserAgent);

            this.tileUrlTemplate = openStreetMapConfiguration.TileUrlTemplate;
        }

        public async ValueTask<OpenStreetMapTile> GetTileAsync(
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

            return new OpenStreetMapTile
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

        private string CreateTileUrl(int zoom, long x, long y)
        {
            return this.tileUrlTemplate
                .Replace("{z}", zoom.ToString(CultureInfo.InvariantCulture))
                    .Replace("{x}", x.ToString(CultureInfo.InvariantCulture))
                        .Replace("{y}", y.ToString(CultureInfo.InvariantCulture));
        }
    }
}
