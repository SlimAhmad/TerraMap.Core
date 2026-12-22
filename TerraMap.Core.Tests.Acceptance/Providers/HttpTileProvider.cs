// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Tiles;

namespace TerraMap.Core.Tests.Acceptance.Providers
{
    internal class HttpTileProvider : ITileProvider
    {
        private readonly HttpClient httpClient;

        public HttpTileProvider(HttpClient httpClient) =>
            this.httpClient = httpClient;

        public string Name => "WireMock";

        public TileCapabilities Capabilities => new TileCapabilities
        {
            MinimumZoom = 0,
            MaximumZoom = 19,
            TileSize = 256,
            IsPersistentCachingAllowed = true,
            IsOfflineDownloadAllowed = false,
            Attribution = "WireMock contributors"
        };

        public async ValueTask<Tile> GetTileAsync(
            TileCoordinate tileCoordinate,
            CancellationToken cancellationToken = default)
        {
            string relativeUrl = $"{tileCoordinate.Zoom}/{tileCoordinate.X}/{tileCoordinate.Y}.png";

            using HttpResponseMessage response =
                await this.httpClient.GetAsync(relativeUrl, cancellationToken);

            if (response.StatusCode is HttpStatusCode.NotFound)
            {
                return null;
            }

            if (response.StatusCode is HttpStatusCode.BadRequest)
            {
                throw new HttpTileProviderValidationException(message: "The server rejected the tile.");
            }

            if (response.IsSuccessStatusCode is false)
            {
                throw new HttpTileProviderDependencyException(message: "The server failed.");
            }

            return new Tile
            {
                Coordinate = tileCoordinate,
                Content = await response.Content.ReadAsByteArrayAsync(cancellationToken),
                ContentType = response.Content.Headers.ContentType?.MediaType,
                EntityTag = response.Headers.ETag?.Tag,
                ExpiresDate = response.Content.Headers.Expires
            };
        }
    }
}
