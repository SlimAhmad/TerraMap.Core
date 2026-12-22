// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Com.Mapbox.Bindgen;
using Com.Mapbox.Common;
using TerraMap.Rendering.MapLibre.Styles;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Rendering.Mapbox.Android.Brokers.Mapboxes
{
    // Mapbox has one interceptor for the whole app, so all maps share this one. The address of a tile
    // says which map asked for it. The host never exists, because its domain is reserved for that.
    internal sealed class TileInterceptor : Java.Lang.Object, IHttpServiceInterceptorInterface
    {
        private const string Prefix = "https://tiles.terramap.invalid/";

        private static readonly ConcurrentDictionary<string,
            Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>>> tileRequestHandlers = new();

        private static readonly Lazy<TileInterceptor> instance = new(() => new TileInterceptor());

        internal static void Add(
            string mapId,
            Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>> tileRequestHandler)
        {
            tileRequestHandlers[mapId] = tileRequestHandler;
            HttpServiceFactory.SetHttpServiceInterceptor(instance.Value);
        }

        internal static void Remove(string mapId) =>
            tileRequestHandlers.TryRemove(mapId, out _);

        internal static string CreateTemplate(string mapId, string mapSourceId) =>
            TileAddress.CreateTemplate(mapSourceId).Replace(TileAddress.Prefix, $"{Prefix}{mapId}/");

        public void OnRequest(HttpRequest request, IHttpServiceInterceptorRequestContinuation continuation)
        {
            if (request.Url.StartsWith(Prefix, StringComparison.Ordinal))
            {
                _ = Task.Run(async () => continuation.Run(await CreateResponseAsync(request)));
            }
            else
            {
                continuation.Run(HttpRequestOrResponse.ValueOf(request));
            }
        }

        public void OnResponse(HttpResponse response, IHttpServiceInterceptorResponseContinuation continuation) =>
            continuation.Run(response);

        private static async ValueTask<HttpRequestOrResponse> CreateResponseAsync(HttpRequest request)
        {
            string[] parts = request.Url[Prefix.Length..].Split('/', count: 2);
            var sceneTileResponse = new SceneTileResponse();

            if (tileRequestHandlers.TryGetValue(parts[0], out var tileRequestHandler))
            {
                sceneTileResponse = await tileRequestHandler(
                    TileAddress.Parse(TileAddress.Prefix + parts[1]),
                    CancellationToken.None);
            }

            // TerraMap has its own cache, which follows the rules of the tile provider.
            var headers = new Dictionary<string, string> { ["cache-control"] = "no-store" };

            var responseData = new HttpResponseData(
                headers,
                GetStatusCode(sceneTileResponse),
                sceneTileResponse.Content ?? []);

            return HttpRequestOrResponse.ValueOf(
                new HttpResponse(requestId: 0, request, ExpectedFactory.CreateValue(responseData)));
        }

        private static int GetStatusCode(SceneTileResponse sceneTileResponse)
        {
            return sceneTileResponse switch
            {
                { IsSuccessful: false } => 503,
                { Content: null or { Length: 0 } } => 404,
                _ => 200
            };
        }
    }
}
