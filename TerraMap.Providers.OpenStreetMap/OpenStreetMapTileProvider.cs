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
using TerraMap.Providers.OpenStreetMap.Models.Providers.Exceptions;
using TerraMap.Providers.OpenStreetMap.Models.Services.Foundations.OpenStreetMapTiles.Exceptions;
using TerraMap.Providers.OpenStreetMap.Services.Foundations.OpenStreetMapTiles;
using Xeptions;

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
        /// Thrown when the name, the user agent or the tile address is missing, or when offline
        /// download is allowed for a public OpenStreetMap server.
        /// </exception>
        public OpenStreetMapTileProvider(OpenStreetMapConfiguration openStreetMapConfiguration)
        {
            ArgumentNullException.ThrowIfNull(openStreetMapConfiguration);
            ArgumentException.ThrowIfNullOrWhiteSpace(openStreetMapConfiguration.Name);
            ArgumentException.ThrowIfNullOrWhiteSpace(openStreetMapConfiguration.UserAgent);
            ArgumentException.ThrowIfNullOrWhiteSpace(openStreetMapConfiguration.TileUrlTemplate);
            ThrowIfPublicServerIsUsedForOfflineDownload(openStreetMapConfiguration);

            ILoggerFactory loggerFactory =
                openStreetMapConfiguration.LoggerFactory ?? NullLoggerFactory.Instance;

            this.openStreetMapBroker = new OpenStreetMapBroker(openStreetMapConfiguration);

            this.openStreetMapTileService = new OpenStreetMapTileService(
                this.openStreetMapBroker,
                dateTimeBroker: new DateTimeBroker(),
                loggingBroker: new LoggingBroker(loggerFactory.CreateLogger<LoggingBroker>()));

            Name = openStreetMapConfiguration.Name;
            Capabilities = CreateCapabilities(openStreetMapConfiguration);
        }

        internal OpenStreetMapTileProvider(IOpenStreetMapTileService openStreetMapTileService) =>
            this.openStreetMapTileService = openStreetMapTileService;

        /// <inheritdoc />
        public string Name { get; }

        /// <inheritdoc />
        public TileCapabilities Capabilities { get; }

        /// <inheritdoc />
        public async ValueTask<Tile> GetTileAsync(
            TileCoordinate tileCoordinate,
            CancellationToken cancellationToken = default)
        {
            try
            {
                return await this.openStreetMapTileService.RetrieveTileAsync(tileCoordinate, cancellationToken);
            }
            catch (OpenStreetMapTileValidationException openStreetMapTileValidationException)
            {
                throw CreateProviderValidationException(
                    openStreetMapTileValidationException.InnerException as Xeption);
            }
            catch (OpenStreetMapTileDependencyValidationException
                openStreetMapTileDependencyValidationException)
            {
                throw CreateProviderValidationException(
                    openStreetMapTileDependencyValidationException.InnerException as Xeption);
            }
            catch (OpenStreetMapTileDependencyException openStreetMapTileDependencyException)
            {
                throw CreateProviderDependencyException(
                    openStreetMapTileDependencyException.InnerException as Xeption);
            }
            catch (OpenStreetMapTileServiceException openStreetMapTileServiceException)
            {
                throw CreateProviderServiceException(
                    openStreetMapTileServiceException.InnerException as Xeption);
            }
        }

        /// <summary>
        /// Closes the connections to the server.
        /// </summary>
        public void Dispose() =>
            this.openStreetMapBroker?.Dispose();

        // The OpenStreetMap tile policy forbids downloading whole areas in advance.
        private static void ThrowIfPublicServerIsUsedForOfflineDownload(
            OpenStreetMapConfiguration openStreetMapConfiguration)
        {
            bool isPublicServer = openStreetMapConfiguration.TileUrlTemplate.Contains(
                "openstreetmap.org",
                StringComparison.OrdinalIgnoreCase);

            if (openStreetMapConfiguration.IsOfflineDownloadAllowed && isPublicServer)
            {
                throw new ArgumentException(
                    message: "The public OpenStreetMap servers don't allow offline downloads. Use another server.",
                    paramName: nameof(openStreetMapConfiguration));
            }
        }

        private static TileCapabilities CreateCapabilities(
            OpenStreetMapConfiguration openStreetMapConfiguration)
        {
            return new TileCapabilities
            {
                MinimumZoom = 0,
                MaximumZoom = openStreetMapConfiguration.MaximumZoom,
                TileSize = TileSize,
                IsPersistentCachingAllowed = true,
                IsOfflineDownloadAllowed = openStreetMapConfiguration.IsOfflineDownloadAllowed,
                Attribution = openStreetMapConfiguration.Attribution
            };
        }

        private static OpenStreetMapTileProviderValidationException CreateProviderValidationException(
            Xeption innerException)
        {
            return new OpenStreetMapTileProviderValidationException(
                message: "OpenStreetMap tile provider validation error occurred, fix the errors and try again.",
                innerException,
                data: innerException.Data);
        }

        private static OpenStreetMapTileProviderDependencyException CreateProviderDependencyException(
            Xeption innerException)
        {
            return new OpenStreetMapTileProviderDependencyException(
                message: "OpenStreetMap tile provider dependency error occurred, contact support.",
                innerException,
                data: innerException.Data);
        }

        private static OpenStreetMapTileProviderServiceException CreateProviderServiceException(
            Xeption innerException)
        {
            return new OpenStreetMapTileProviderServiceException(
                message: "OpenStreetMap tile provider service error occurred, contact support.",
                innerException,
                data: innerException.Data);
        }
    }
}
