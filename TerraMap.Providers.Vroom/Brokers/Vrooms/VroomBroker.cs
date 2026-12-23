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
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Vroom.Models.Brokers.Vrooms;
using TerraMap.Providers.Vroom.Models.Configurations;

namespace TerraMap.Providers.Vroom.Brokers.Vrooms
{
    internal sealed class VroomBroker : IVroomBroker, IDisposable
    {
        private readonly HttpClient httpClient;
        private readonly JsonSerializerOptions jsonSerializerOptions;
        private readonly string serverUrl;

        public VroomBroker(VroomConfiguration vroomConfiguration)
        {
            var httpClientHandler = new HttpClientHandler();
            httpClientHandler.AutomaticDecompression = DecompressionMethods.All;
            this.httpClient = new HttpClient(httpClientHandler);
            this.httpClient.Timeout = vroomConfiguration.Timeout;

            this.httpClient.DefaultRequestHeaders.TryAddWithoutValidation(
                name: "User-Agent",
                value: vroomConfiguration.UserAgent);

            this.jsonSerializerOptions = CreateJsonSerializerOptions(vroomConfiguration);
            this.serverUrl = vroomConfiguration.ServerUrl.TrimEnd('/');
        }

        // VROOM tells what went wrong as JSON, next to a status that depends on the kind of error,
        // so those answers are read like any other.
        public async ValueTask<VroomPlanResponse> PostPlanRequestAsync(
            VroomPlanRequest vroomPlanRequest,
            CancellationToken cancellationToken = default)
        {
            using HttpResponseMessage httpResponseMessage = await this.httpClient.PostAsJsonAsync(
                $"{this.serverUrl}/",
                vroomPlanRequest,
                this.jsonSerializerOptions,
                cancellationToken);

            if (httpResponseMessage.StatusCode is not (HttpStatusCode.BadRequest
                or HttpStatusCode.RequestEntityTooLarge
                or HttpStatusCode.InternalServerError))
            {
                httpResponseMessage.EnsureSuccessStatusCode();
            }

            return await httpResponseMessage.Content.ReadFromJsonAsync<VroomPlanResponse>(
                this.jsonSerializerOptions,
                cancellationToken);
        }

        public void Dispose() =>
            this.httpClient.Dispose();

        private static JsonSerializerOptions CreateJsonSerializerOptions(VroomConfiguration vroomConfiguration)
        {
            var profileNames = new Dictionary<RouteProfile, string>(vroomConfiguration.ProfileNames);

            return new JsonSerializerOptions
            {
                Converters = { new VroomProfileConverter(profileNames) },
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
            };
        }
    }
}
