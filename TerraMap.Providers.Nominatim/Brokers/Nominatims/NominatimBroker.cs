// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Providers.Nominatim.Models.Brokers.Nominatims;
using TerraMap.Providers.Nominatim.Models.Configurations;

namespace TerraMap.Providers.Nominatim.Brokers.Nominatims
{
    internal sealed class NominatimBroker : INominatimBroker, IDisposable
    {
        // Nominatim writes coordinates as text.
        private static readonly JsonSerializerOptions jsonSerializerOptions =
            new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
                PropertyNameCaseInsensitive = true,
                NumberHandling = JsonNumberHandling.AllowReadingFromString
            };

        private readonly HttpClient httpClient;
        private readonly string serverUrl;

        public NominatimBroker(NominatimConfiguration nominatimConfiguration)
        {
            var httpClientHandler = new HttpClientHandler();
            httpClientHandler.AutomaticDecompression = DecompressionMethods.All;
            this.httpClient = new HttpClient(httpClientHandler);
            this.httpClient.Timeout = nominatimConfiguration.Timeout;

            this.httpClient.DefaultRequestHeaders.TryAddWithoutValidation(
                name: "User-Agent",
                value: nominatimConfiguration.UserAgent);

            this.serverUrl = nominatimConfiguration.ServerUrl.TrimEnd('/');
        }

        public async ValueTask<List<NominatimPlace>> GetPlacesAsync(
            NominatimSearch nominatimSearch,
            CancellationToken cancellationToken = default)
        {
            string bounded = nominatimSearch.IsBounded ? "1" : null;
            string limit = nominatimSearch.Limit.ToString(CultureInfo.InvariantCulture);

            string relativeUrl = "search?format=jsonv2&addressdetails=1"
                + CreateParameter("q", nominatimSearch.Query)
                + CreateParameter("layer", nominatimSearch.Layer)
                + CreateParameter("viewbox", nominatimSearch.ViewBox)
                + CreateParameter("bounded", bounded)
                + CreateParameter("countrycodes", nominatimSearch.CountryCodes)
                + CreateParameter("accept-language", nominatimSearch.Language)
                + CreateParameter("limit", limit);

            return await GetAsync<List<NominatimPlace>>(relativeUrl, cancellationToken);
        }

        public async ValueTask<NominatimPlace> GetPlaceByCoordinateAsync(
            double latitude,
            double longitude,
            string language,
            CancellationToken cancellationToken = default)
        {
            string relativeUrl = "reverse?format=jsonv2&addressdetails=1&layer=address"
                + CreateParameter("lat", latitude.ToString("0.#######", CultureInfo.InvariantCulture))
                + CreateParameter("lon", longitude.ToString("0.#######", CultureInfo.InvariantCulture))
                + CreateParameter("accept-language", language);

            return await GetAsync<NominatimPlace>(relativeUrl, cancellationToken);
        }

        public void Dispose() =>
            this.httpClient.Dispose();

        private async ValueTask<T> GetAsync<T>(string relativeUrl, CancellationToken cancellationToken)
        {
            return await this.httpClient.GetFromJsonAsync<T>(
                $"{this.serverUrl}/{relativeUrl}",
                jsonSerializerOptions,
                cancellationToken);
        }

        private static string CreateParameter(string name, string value) =>
            value is null ? string.Empty : $"&{name}={Uri.EscapeDataString(value)}";
    }
}
