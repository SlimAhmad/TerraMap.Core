// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using TerraMap.Abstractions.Tiles;
using TerraMap.Providers.OpenStreetMap.Brokers.DateTimes;
using TerraMap.Providers.OpenStreetMap.Brokers.Loggings;
using TerraMap.Providers.OpenStreetMap.Brokers.OpenStreetMaps;
using TerraMap.Providers.OpenStreetMap.Models.Configurations;
using TerraMap.Providers.OpenStreetMap.Services.Foundations.OpenStreetMapTiles;

namespace TerraMap.Providers.OpenStreetMap
{
    /// <summary>
    /// Gets raster tiles from OpenStreetMap, or from any server that uses the same addresses.
    /// </summary>
    public sealed class OpenStreetMapTileProvider : ITileProvider, IDisposable
    {
        private const int TileSize = 256;
        private readonly OpenStreetMapBroker openStreetMapBroker;
        private readonly IOpenStreetMapTileService openStreetMapTileService;

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenStreetMapTileProvider"/> class.
        /// </summary>
        /// <param name="openStreetMapConfiguration">The server and app settings to use.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="openStreetMapConfiguration"/> is null.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when the user agent or the tile address is missing.
        /// </exception>
        public OpenStreetMapTileProvider(OpenStreetMapConfiguration openStreetMapConfiguration)
        {
            ArgumentNullException.ThrowIfNull(openStreetMapConfiguration);
            ArgumentException.ThrowIfNullOrWhiteSpace(openStreetMapConfiguration.UserAgent);
            ArgumentException.ThrowIfNullOrWhiteSpace(openStreetMapConfiguration.TileUrlTemplate);

            ILoggerFactory loggerFactory =
                openStreetMapConfiguration.LoggerFactory ?? NullLoggerFactory.Instance;

            this.openStreetMapBroker = new OpenStreetMapBroker(openStreetMapConfiguration);

            this.openStreetMapTileService = new OpenStreetMapTileService(
                this.openStreetMapBroker,
                dateTimeBroker: new DateTimeBroker(),
                loggingBroker: new LoggingBroker(loggerFactory.CreateLogger<LoggingBroker>()));

            Name = openStreetMapConfiguration.TileUrlTemplate;
            Capabilities = CreateCapabilities(openStreetMapConfiguration);
        }

        internal OpenStreetMapTileProvider(IOpenStreetMapTileService openStreetMapTileService) =>
            this.openStreetMapTileService = openStreetMapTileService;

        /// <summary>
        /// Gets the address template of the server, so tiles of different servers never mix in a cache.
        /// </summary>
        public string Name { get; }

        /// <inheritdoc />
        public TileCapabilities Capabilities { get; }

        /// <inheritdoc />
        public async ValueTask<Tile> GetTileAsync(
            TileCoordinate tileCoordinate,
            CancellationToken cancellationToken = default)
        {
            return await this.openStreetMapTileService.RetrieveTileAsync(tileCoordinate, cancellationToken);
        }

        /// <summary>
        /// Closes the connections to the server.
        /// </summary>
        public void Dispose() =>
            this.openStreetMapBroker?.Dispose();

        // The OpenStreetMap tile policy forbids downloading whole areas in advance.
        private static TileCapabilities CreateCapabilities(
            OpenStreetMapConfiguration openStreetMapConfiguration)
        {
            return new TileCapabilities
            {
                MinimumZoom = 0,
                MaximumZoom = openStreetMapConfiguration.MaximumZoom,
                TileSize = TileSize,
                IsPersistentCachingAllowed = true,
                IsOfflineDownloadAllowed = false,
                Attribution = openStreetMapConfiguration.Attribution
            };
        }
    }
}
