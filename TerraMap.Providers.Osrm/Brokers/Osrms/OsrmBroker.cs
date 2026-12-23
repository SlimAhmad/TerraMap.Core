// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Osrm.Models.Configurations;

namespace TerraMap.Providers.Osrm.Brokers.Osrms
{
    internal sealed partial class OsrmBroker : IOsrmBroker, IDisposable
    {
        private static readonly JsonSerializerOptions jsonSerializerOptions =
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

        private readonly HttpClient httpClient;
        private readonly Dictionary<RouteProfile, string> serverUrls;

        public OsrmBroker(OsrmConfiguration osrmConfiguration)
        {
            var httpClientHandler = new HttpClientHandler();
            httpClientHandler.AutomaticDecompression = DecompressionMethods.All;
            this.httpClient = new HttpClient(httpClientHandler);
            this.httpClient.Timeout = osrmConfiguration.Timeout;

            this.httpClient.DefaultRequestHeaders.TryAddWithoutValidation(
                name: "User-Agent",
                value: osrmConfiguration.UserAgent);

            this.serverUrls = new Dictionary<RouteProfile, string>(osrmConfiguration.ServerUrls);
        }

        public void Dispose() =>
            this.httpClient.Dispose();

        // OSRM answers a request that it can't fulfil with 400 and the reason as JSON, for example
        // when there is no route, so the answer is read like any other.
        private async ValueTask<T> GetAsync<T>(
            RouteProfile routeProfile,
            string relativeUrl,
            CancellationToken cancellationToken)
        {
            string url = $"{this.serverUrls[routeProfile].TrimEnd('/')}/{relativeUrl}";

            using HttpResponseMessage httpResponseMessage =
                await this.httpClient.GetAsync(url, cancellationToken);

            if (httpResponseMessage.StatusCode is not HttpStatusCode.BadRequest)
            {
                httpResponseMessage.EnsureSuccessStatusCode();
            }

            return await httpResponseMessage.Content.ReadFromJsonAsync<T>(
                jsonSerializerOptions,
                cancellationToken);
        }

        private static string GetProfileName(RouteProfile routeProfile) =>
            routeProfile.ToString().ToLowerInvariant();
    }
}
