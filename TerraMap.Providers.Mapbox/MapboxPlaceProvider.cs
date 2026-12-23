// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using TerraMap.Abstractions.Places;
using TerraMap.Providers.Mapbox.Brokers.Loggings;
using TerraMap.Providers.Mapbox.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Configurations;
using TerraMap.Providers.Mapbox.Models.Providers.Exceptions;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxPlaces.Exceptions;
using TerraMap.Providers.Mapbox.Services.Foundations.MapboxPlaces;
using Xeptions;

namespace TerraMap.Providers.Mapbox
{
    /// <summary>
    /// Gets places from Mapbox. Use it in desktop apps, on the web and on servers: in mobile apps,
    /// Mapbox's terms only allow its mobile SDKs. The terms also forbid storing the results.
    /// </summary>
    public sealed class MapboxPlaceProvider : IPlaceProvider, IDisposable
    {
        private readonly IDisposable mapboxBroker;
        private readonly IMapboxPlaceService mapboxPlaceService;

        /// <summary>
        /// Initializes a new instance of the <see cref="MapboxPlaceProvider"/> class.
        /// </summary>
        /// <param name="mapboxConfiguration">The server and app settings to use.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="mapboxConfiguration"/> is null.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when a required setting is missing.
        /// </exception>
        public MapboxPlaceProvider(MapboxConfiguration mapboxConfiguration)
            : this(mapboxConfiguration, CreateMapboxBroker(mapboxConfiguration))
        { }

        internal MapboxPlaceProvider(MapboxConfiguration mapboxConfiguration, IMapboxBroker mapboxBroker)
        {
            ILoggerFactory loggerFactory =
                mapboxConfiguration.LoggerFactory ?? NullLoggerFactory.Instance;

            this.mapboxBroker = mapboxBroker as IDisposable;

            this.mapboxPlaceService = new MapboxPlaceService(
                mapboxBroker,
                loggingBroker: new LoggingBroker(loggerFactory.CreateLogger<LoggingBroker>()));

            Name = "Mapbox";
            Capabilities = CreateCapabilities(mapboxConfiguration);
        }

        internal MapboxPlaceProvider(IMapboxPlaceService mapboxPlaceService) =>
            this.mapboxPlaceService = mapboxPlaceService;

        /// <inheritdoc />
        public string Name { get; }

        /// <inheritdoc />
        public PlaceCapabilities Capabilities { get; }

        /// <inheritdoc />
        public async ValueTask<List<Place>> GetPlacesAsync(
            PlaceRequest placeRequest,
            CancellationToken cancellationToken = default)
        {
            try
            {
                return await this.mapboxPlaceService.RetrievePlacesAsync(placeRequest, cancellationToken);
            }
            catch (MapboxPlaceValidationException mapboxPlaceValidationException)
            {
                throw CreateProviderValidationException(
                    mapboxPlaceValidationException.InnerException as Xeption);
            }
            catch (MapboxPlaceDependencyValidationException mapboxPlaceDependencyValidationException)
            {
                throw CreateProviderValidationException(
                    mapboxPlaceDependencyValidationException.InnerException as Xeption);
            }
            catch (MapboxPlaceDependencyException mapboxPlaceDependencyException)
            {
                throw CreateProviderDependencyException(
                    mapboxPlaceDependencyException.InnerException as Xeption);
            }
            catch (MapboxPlaceServiceException mapboxPlaceServiceException)
            {
                throw CreateProviderServiceException(
                    mapboxPlaceServiceException.InnerException as Xeption);
            }
        }

        /// <summary>
        /// Closes the connections to the server.
        /// </summary>
        public void Dispose() =>
            this.mapboxBroker?.Dispose();

        private static MapboxBroker CreateMapboxBroker(MapboxConfiguration mapboxConfiguration)
        {
            ArgumentNullException.ThrowIfNull(mapboxConfiguration);
            ArgumentException.ThrowIfNullOrWhiteSpace(mapboxConfiguration.AccessToken);
            ArgumentException.ThrowIfNullOrWhiteSpace(mapboxConfiguration.BaseUrl);
            AccessTokenRules.ThrowIfSecret(mapboxConfiguration.AccessToken);

            return new MapboxBroker(mapboxConfiguration);
        }

        private static PlaceCapabilities CreateCapabilities(MapboxConfiguration mapboxConfiguration)
        {
            return new PlaceCapabilities
            {
                IsCenterSupported = true,
                IsBoundsSupported = true,
                MaximumResultCount = 10,
                Attribution = mapboxConfiguration.Attribution
            };
        }

        private static MapboxPlaceProviderValidationException CreateProviderValidationException(
            Xeption innerException)
        {
            return new MapboxPlaceProviderValidationException(
                message: "Mapbox place provider validation error occurred, fix the errors and try again.",
                innerException,
                data: innerException.Data);
        }

        private static MapboxPlaceProviderDependencyException CreateProviderDependencyException(
            Xeption innerException)
        {
            return new MapboxPlaceProviderDependencyException(
                message: "Mapbox place provider dependency error occurred, contact support.",
                innerException,
                data: innerException.Data);
        }

        private static MapboxPlaceProviderServiceException CreateProviderServiceException(
            Xeption innerException)
        {
            return new MapboxPlaceProviderServiceException(
                message: "Mapbox place provider service error occurred, contact support.",
                innerException,
                data: innerException.Data);
        }
    }
}
