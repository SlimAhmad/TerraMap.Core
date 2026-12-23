// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Providers.Valhalla.Models.Brokers.Valhallas;
using TerraMap.Providers.Valhalla.Models.Configurations;

namespace TerraMap.Providers.Valhalla.Brokers.Valhallas
{
    internal sealed class ValhallaBroker : IValhallaBroker, IDisposable
    {
        private static readonly JsonSerializerOptions jsonSerializerOptions = new JsonSerializerOptions
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
        };

        private readonly HttpClient httpClient;
        private readonly string serverUrl;

        public ValhallaBroker(ValhallaConfiguration valhallaConfiguration)
        {
            var httpClientHandler = new HttpClientHandler();
            httpClientHandler.AutomaticDecompression = DecompressionMethods.All;
            this.httpClient = new HttpClient(httpClientHandler);
            this.httpClient.Timeout = valhallaConfiguration.Timeout;

            this.httpClient.DefaultRequestHeaders.TryAddWithoutValidation(
                name: "User-Agent",
                value: valhallaConfiguration.UserAgent);

            this.serverUrl = valhallaConfiguration.ServerUrl.TrimEnd('/');
        }

        public async ValueTask<ValhallaRouteResponse> PostRouteRequestAsync(
            ValhallaRouteRequest valhallaRouteRequest,
            CancellationToken cancellationToken = default)
        {
            return await PostAsync<ValhallaRouteRequest, ValhallaRouteResponse>(
                relativeUrl: "route",
                valhallaRouteRequest,
                cancellationToken);
        }

        public async ValueTask<ValhallaMatrixResponse> PostMatrixRequestAsync(
            ValhallaMatrixRequest valhallaMatrixRequest,
            CancellationToken cancellationToken = default)
        {
            return await PostAsync<ValhallaMatrixRequest, ValhallaMatrixResponse>(
                relativeUrl: "sources_to_targets",
                valhallaMatrixRequest,
                cancellationToken);
        }

        public async ValueTask<ValhallaTripResponse> PostTripRequestAsync(
            ValhallaRouteRequest valhallaRouteRequest,
            CancellationToken cancellationToken = default)
        {
            return await PostAsync<ValhallaRouteRequest, ValhallaTripResponse>(
                relativeUrl: "optimized_route",
                valhallaRouteRequest,
                cancellationToken);
        }

        public void Dispose() =>
            this.httpClient.Dispose();

        // Valhalla answers a request that it can't fulfil with 400 and the reason as JSON, for
        // example when there is no route, so the answer is read like any other.
        private async ValueTask<TResult> PostAsync<TContent, TResult>(
            string relativeUrl,
            TContent content,
            CancellationToken cancellationToken)
        {
            using HttpResponseMessage httpResponseMessage = await this.httpClient.PostAsJsonAsync(
                $"{this.serverUrl}/{relativeUrl}",
                content,
                jsonSerializerOptions,
                cancellationToken);

            if (httpResponseMessage.StatusCode is not HttpStatusCode.BadRequest)
            {
                httpResponseMessage.EnsureSuccessStatusCode();
            }

            return await httpResponseMessage.Content.ReadFromJsonAsync<TResult>(
                jsonSerializerOptions,
                cancellationToken);
        }
    }
}
