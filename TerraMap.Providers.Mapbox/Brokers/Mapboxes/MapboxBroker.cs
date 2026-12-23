// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Configurations;

namespace TerraMap.Providers.Mapbox.Brokers.Mapboxes
{
    internal sealed partial class MapboxBroker : IMapboxBroker, IDisposable
    {
        private static readonly JsonSerializerOptions jsonSerializerOptions =
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

        private readonly HttpClient httpClient;
        private readonly string tileUrlTemplate;
        private readonly string baseUrl;
        private readonly string accessToken;
        private readonly string drivingProfileName;

        public MapboxBroker(MapboxConfiguration mapboxConfiguration)
        {
            var httpClientHandler = new HttpClientHandler();
            httpClientHandler.AutomaticDecompression = DecompressionMethods.All;
            this.httpClient = new HttpClient(httpClientHandler);
            this.httpClient.Timeout = mapboxConfiguration.Timeout;
            this.tileUrlTemplate = CreateTileUrlTemplate(mapboxConfiguration);
            this.baseUrl = mapboxConfiguration.BaseUrl.TrimEnd('/');
            this.accessToken = Uri.EscapeDataString(mapboxConfiguration.AccessToken);
            this.drivingProfileName = mapboxConfiguration.IsTrafficIncluded ? "driving-traffic" : "driving";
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

        // Mapbox explains why it can't fulfil a request as JSON, with 404 or 422, so that answer is
        // read like any other.
        private async ValueTask<T> GetAsync<T>(string relativeUrl, CancellationToken cancellationToken)
        {
            using HttpResponseMessage httpResponseMessage = await this.httpClient.GetAsync(
                $"{this.baseUrl}/{relativeUrl}&access_token={this.accessToken}",
                cancellationToken);

            if (httpResponseMessage.StatusCode
                is not (HttpStatusCode.NotFound or HttpStatusCode.UnprocessableEntity))
            {
                httpResponseMessage.EnsureSuccessStatusCode();
            }

            return await httpResponseMessage.Content.ReadFromJsonAsync<T>(
                jsonSerializerOptions,
                cancellationToken);
        }

        private string GetProfileName(RouteProfile routeProfile)
        {
            return routeProfile is RouteProfile.Driving
                ? this.drivingProfileName
                : routeProfile.ToString().ToLowerInvariant();
        }

        private static string CreateParameter(string name, string value) =>
            value is null ? string.Empty : $"&{name}={Uri.EscapeDataString(value)}";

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
