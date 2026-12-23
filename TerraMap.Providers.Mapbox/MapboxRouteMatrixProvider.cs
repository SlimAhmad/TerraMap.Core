// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Mapbox.Brokers.Loggings;
using TerraMap.Providers.Mapbox.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Configurations;
using TerraMap.Providers.Mapbox.Models.Providers.Exceptions;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxRouteMatrices.Exceptions;
using TerraMap.Providers.Mapbox.Services.Foundations.MapboxRouteMatrices;
using Xeptions;

namespace TerraMap.Providers.Mapbox
{
    /// <summary>
    /// Gets route matrices from Mapbox. Use it in desktop apps, on the web and on servers: in mobile apps,
    /// Mapbox's terms only allow its mobile SDKs. The terms also forbid storing the results.
    /// </summary>
    public sealed class MapboxRouteMatrixProvider : IRouteMatrixProvider, IDisposable
    {
        private readonly MapboxBroker mapboxBroker;
        private readonly IMapboxRouteMatrixService mapboxRouteMatrixService;

        /// <summary>
        /// Initializes a new instance of the <see cref="MapboxRouteMatrixProvider"/> class.
        /// </summary>
        /// <param name="mapboxConfiguration">The server and app settings to use.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="mapboxConfiguration"/> is null.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when a required setting is missing.
        /// </exception>
        public MapboxRouteMatrixProvider(MapboxConfiguration mapboxConfiguration)
        {
            ArgumentNullException.ThrowIfNull(mapboxConfiguration);
            ArgumentException.ThrowIfNullOrWhiteSpace(mapboxConfiguration.AccessToken);
            ArgumentException.ThrowIfNullOrWhiteSpace(mapboxConfiguration.BaseUrl);
            AccessTokenRules.ThrowIfSecret(mapboxConfiguration.AccessToken);

            ILoggerFactory loggerFactory =
                mapboxConfiguration.LoggerFactory ?? NullLoggerFactory.Instance;

            this.mapboxBroker = new MapboxBroker(mapboxConfiguration);

            this.mapboxRouteMatrixService = new MapboxRouteMatrixService(
                this.mapboxBroker,
                loggingBroker: new LoggingBroker(loggerFactory.CreateLogger<LoggingBroker>()));

            Name = "Mapbox";
            Capabilities = CreateCapabilities(mapboxConfiguration);
        }

        internal MapboxRouteMatrixProvider(IMapboxRouteMatrixService mapboxRouteMatrixService) =>
            this.mapboxRouteMatrixService = mapboxRouteMatrixService;

        /// <inheritdoc />
        public string Name { get; }

        /// <inheritdoc />
        public RouteMatrixCapabilities Capabilities { get; }

        /// <inheritdoc />
        public async ValueTask<RouteMatrix> GetRouteMatrixAsync(
            RouteMatrixRequest routeMatrixRequest,
            CancellationToken cancellationToken = default)
        {
            try
            {
                return await this.mapboxRouteMatrixService.RetrieveRouteMatrixAsync(
                    routeMatrixRequest,
                    cancellationToken);
            }
            catch (MapboxRouteMatrixValidationException mapboxRouteMatrixValidationException)
            {
                throw CreateProviderValidationException(
                    mapboxRouteMatrixValidationException.InnerException as Xeption);
            }
            catch (MapboxRouteMatrixDependencyValidationException mapboxRouteMatrixDependencyValidationException)
            {
                throw CreateProviderValidationException(
                    mapboxRouteMatrixDependencyValidationException.InnerException as Xeption);
            }
            catch (MapboxRouteMatrixDependencyException mapboxRouteMatrixDependencyException)
            {
                throw CreateProviderDependencyException(
                    mapboxRouteMatrixDependencyException.InnerException as Xeption);
            }
            catch (MapboxRouteMatrixServiceException mapboxRouteMatrixServiceException)
            {
                throw CreateProviderServiceException(
                    mapboxRouteMatrixServiceException.InnerException as Xeption);
            }
        }

        /// <summary>
        /// Closes the connections to the server.
        /// </summary>
        public void Dispose() =>
            this.mapboxBroker?.Dispose();

        private static RouteMatrixCapabilities CreateCapabilities(MapboxConfiguration mapboxConfiguration)
        {
            return new RouteMatrixCapabilities
            {
                Profiles = [RouteProfile.Driving, RouteProfile.Cycling, RouteProfile.Walking],
                MaximumCoordinateCount = mapboxConfiguration.IsTrafficIncluded ? 10 : 25,
                Attribution = mapboxConfiguration.Attribution
            };
        }

        private static MapboxRouteMatrixProviderValidationException CreateProviderValidationException(
            Xeption innerException)
        {
            return new MapboxRouteMatrixProviderValidationException(
                message: "Mapbox route matrix provider validation error occurred, fix the errors and try again.",
                innerException,
                data: innerException.Data);
        }

        private static MapboxRouteMatrixProviderDependencyException CreateProviderDependencyException(
            Xeption innerException)
        {
            return new MapboxRouteMatrixProviderDependencyException(
                message: "Mapbox route matrix provider dependency error occurred, contact support.",
                innerException,
                data: innerException.Data);
        }

        private static MapboxRouteMatrixProviderServiceException CreateProviderServiceException(
            Xeption innerException)
        {
            return new MapboxRouteMatrixProviderServiceException(
                message: "Mapbox route matrix provider service error occurred, contact support.",
                innerException,
                data: innerException.Data);
        }
    }
}
