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
using TerraMap.Providers.Mapbox.Brokers.DateTimes;
using TerraMap.Providers.Mapbox.Brokers.Loggings;
using TerraMap.Providers.Mapbox.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Configurations;
using TerraMap.Providers.Mapbox.Models.Providers.Exceptions;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxTiles.Exceptions;
using TerraMap.Providers.Mapbox.Services.Foundations.MapboxTiles;
using Xeptions;

namespace TerraMap.Providers.Mapbox
{
    /// <summary>
    /// Gets raster tiles of a Mapbox style from the Static Tiles API.
    /// </summary>
    /// <remarks>
    /// Use it in desktop apps, on the web and on servers. In mobile apps, Mapbox's terms only allow
    /// its mobile SDKs. The map must also show the Mapbox logo.
    /// </remarks>
    public sealed class MapboxTileProvider : ITileProvider, IDisposable
    {
        private const int MinimumZoom = 0;
        private const int MaximumZoom = 22;
        private const string SecretTokenPrefix = "sk.";
        private readonly MapboxBroker mapboxBroker;
        private readonly IMapboxTileService mapboxTileService;

        /// <summary>
        /// Initializes a new instance of the <see cref="MapboxTileProvider"/> class.
        /// </summary>
        /// <param name="mapboxConfiguration">The style, the access token and the other settings to use.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="mapboxConfiguration"/> is null.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when a setting is missing, when the tile size isn't 256 or 512, or when the access
        /// token is a secret one.
        /// </exception>
        public MapboxTileProvider(MapboxConfiguration mapboxConfiguration)
        {
            ArgumentNullException.ThrowIfNull(mapboxConfiguration);
            ArgumentException.ThrowIfNullOrWhiteSpace(mapboxConfiguration.AccessToken);
            ArgumentException.ThrowIfNullOrWhiteSpace(mapboxConfiguration.StyleOwner);
            ArgumentException.ThrowIfNullOrWhiteSpace(mapboxConfiguration.StyleId);
            ArgumentException.ThrowIfNullOrWhiteSpace(mapboxConfiguration.BaseUrl);
            ValidateAccessTokenIsNotSecret(mapboxConfiguration.AccessToken);
            ValidateTileSize(mapboxConfiguration.TileSize);

            ILoggerFactory loggerFactory =
                mapboxConfiguration.LoggerFactory ?? NullLoggerFactory.Instance;

            this.mapboxBroker = new MapboxBroker(mapboxConfiguration);

            this.mapboxTileService = new MapboxTileService(
                this.mapboxBroker,
                dateTimeBroker: new DateTimeBroker(),
                loggingBroker: new LoggingBroker(loggerFactory.CreateLogger<LoggingBroker>()));

            Name = CreateName(mapboxConfiguration);
            Capabilities = CreateCapabilities(mapboxConfiguration);
        }

        internal MapboxTileProvider(IMapboxTileService mapboxTileService) =>
            this.mapboxTileService = mapboxTileService;

        /// <summary>
        /// Gets a name for the style and the tile size, so that different tiles never mix in a cache.
        /// </summary>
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
                return await this.mapboxTileService.RetrieveTileAsync(tileCoordinate, cancellationToken);
            }
            catch (MapboxTileValidationException mapboxTileValidationException)
            {
                throw CreateProviderValidationException(
                    mapboxTileValidationException.InnerException as Xeption);
            }
            catch (MapboxTileDependencyValidationException
                mapboxTileDependencyValidationException)
            {
                throw CreateProviderValidationException(
                    mapboxTileDependencyValidationException.InnerException as Xeption);
            }
            catch (MapboxTileDependencyException mapboxTileDependencyException)
            {
                throw CreateProviderDependencyException(
                    mapboxTileDependencyException.InnerException as Xeption);
            }
            catch (MapboxTileServiceException mapboxTileServiceException)
            {
                throw CreateProviderServiceException(
                    mapboxTileServiceException.InnerException as Xeption);
            }
        }

        /// <summary>
        /// Closes the connections to the server.
        /// </summary>
        public void Dispose() =>
            this.mapboxBroker?.Dispose();

        private static void ValidateAccessTokenIsNotSecret(string accessToken)
        {
            if (accessToken.StartsWith(SecretTokenPrefix, StringComparison.Ordinal))
            {
                throw new ArgumentException("Use a public access token. A secret one must not be in an app.");
            }
        }

        private static void ValidateTileSize(int tileSize)
        {
            if (tileSize is not (256 or 512))
            {
                throw new ArgumentException("The tile size must be 256 or 512.");
            }
        }

        private static string CreateName(MapboxConfiguration mapboxConfiguration)
        {
            string density = mapboxConfiguration.IsHighDensity ? "@2x" : string.Empty;

            return $"Mapbox/{mapboxConfiguration.StyleOwner}/{mapboxConfiguration.StyleId}" +
                $"/{mapboxConfiguration.TileSize}{density}";
        }

        // Mapbox's terms forbid downloading whole areas in advance.
        private static TileCapabilities CreateCapabilities(
            MapboxConfiguration mapboxConfiguration)
        {
            return new TileCapabilities
            {
                MinimumZoom = MinimumZoom,
                MaximumZoom = MaximumZoom,
                TileSize = mapboxConfiguration.TileSize,
                IsPersistentCachingAllowed = mapboxConfiguration.IsPersistentCachingAllowed,
                IsOfflineDownloadAllowed = false,
                Attribution = mapboxConfiguration.Attribution
            };
        }

        private static MapboxTileProviderValidationException CreateProviderValidationException(
            Xeption innerException)
        {
            return new MapboxTileProviderValidationException(
                message: "Mapbox tile provider validation error occurred, fix the errors and try again.",
                innerException,
                data: innerException.Data);
        }

        private static MapboxTileProviderDependencyException CreateProviderDependencyException(
            Xeption innerException)
        {
            return new MapboxTileProviderDependencyException(
                message: "Mapbox tile provider dependency error occurred, contact support.",
                innerException,
                data: innerException.Data);
        }

        private static MapboxTileProviderServiceException CreateProviderServiceException(
            Xeption innerException)
        {
            return new MapboxTileProviderServiceException(
                message: "Mapbox tile provider service error occurred, contact support.",
                innerException,
                data: innerException.Data);
        }
    }
}
