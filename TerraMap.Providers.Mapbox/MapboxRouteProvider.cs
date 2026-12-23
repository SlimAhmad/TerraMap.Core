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
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Mapbox.Brokers.Loggings;
using TerraMap.Providers.Mapbox.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Configurations;
using TerraMap.Providers.Mapbox.Models.Providers.Exceptions;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxRoutes.Exceptions;
using TerraMap.Providers.Mapbox.Services.Foundations.MapboxRoutes;
using Xeptions;

namespace TerraMap.Providers.Mapbox
{
    /// <summary>
    /// Gets routes from Mapbox. Use it in desktop apps, on the web and on servers: in mobile apps,
    /// Mapbox's terms only allow its mobile SDKs. The terms also forbid storing the results.
    /// </summary>
    public sealed class MapboxRouteProvider : IRouteProvider, IDisposable
    {
        private readonly IDisposable mapboxBroker;
        private readonly IMapboxRouteService mapboxRouteService;

        /// <summary>
        /// Initializes a new instance of the <see cref="MapboxRouteProvider"/> class.
        /// </summary>
        /// <param name="mapboxConfiguration">The server and app settings to use.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="mapboxConfiguration"/> is null.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when a required setting is missing.
        /// </exception>
        public MapboxRouteProvider(MapboxConfiguration mapboxConfiguration)
            : this(mapboxConfiguration, CreateMapboxBroker(mapboxConfiguration))
        { }

        internal MapboxRouteProvider(MapboxConfiguration mapboxConfiguration, IMapboxBroker mapboxBroker)
        {
            ILoggerFactory loggerFactory =
                mapboxConfiguration.LoggerFactory ?? NullLoggerFactory.Instance;

            this.mapboxBroker = mapboxBroker as IDisposable;

            this.mapboxRouteService = new MapboxRouteService(
                mapboxBroker,
                loggingBroker: new LoggingBroker(loggerFactory.CreateLogger<LoggingBroker>()));

            Name = "Mapbox";
            Capabilities = CreateCapabilities(mapboxConfiguration);
        }

        internal MapboxRouteProvider(IMapboxRouteService mapboxRouteService) =>
            this.mapboxRouteService = mapboxRouteService;

        /// <inheritdoc />
        public string Name { get; }

        /// <inheritdoc />
        public RouteCapabilities Capabilities { get; }

        /// <inheritdoc />
        public async ValueTask<List<Route>> GetRoutesAsync(
            RouteRequest routeRequest,
            CancellationToken cancellationToken = default)
        {
            try
            {
                return await this.mapboxRouteService.RetrieveRoutesAsync(routeRequest, cancellationToken);
            }
            catch (MapboxRouteValidationException mapboxRouteValidationException)
            {
                throw CreateProviderValidationException(
                    mapboxRouteValidationException.InnerException as Xeption);
            }
            catch (MapboxRouteDependencyValidationException mapboxRouteDependencyValidationException)
            {
                throw CreateProviderValidationException(
                    mapboxRouteDependencyValidationException.InnerException as Xeption);
            }
            catch (MapboxRouteDependencyException mapboxRouteDependencyException)
            {
                throw CreateProviderDependencyException(
                    mapboxRouteDependencyException.InnerException as Xeption);
            }
            catch (MapboxRouteServiceException mapboxRouteServiceException)
            {
                throw CreateProviderServiceException(
                    mapboxRouteServiceException.InnerException as Xeption);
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

        private static RouteCapabilities CreateCapabilities(MapboxConfiguration mapboxConfiguration)
        {
            return new RouteCapabilities
            {
                Profiles = [RouteProfile.Driving, RouteProfile.Cycling, RouteProfile.Walking],
                MaximumWaypointCount = 25,

                VehicleLimits = new Dictionary<RouteProfile, List<RouteVehicleLimit>>
                {
                    [RouteProfile.Driving] =
                    [
                        RouteVehicleLimit.Height,
                        RouteVehicleLimit.Width,
                        RouteVehicleLimit.Weight
                    ]
                },

                IsAlternativesSupported = true,
                Attribution = mapboxConfiguration.Attribution
            };
        }

        private static MapboxRouteProviderValidationException CreateProviderValidationException(
            Xeption innerException)
        {
            return new MapboxRouteProviderValidationException(
                message: "Mapbox route provider validation error occurred, fix the errors and try again.",
                innerException,
                data: innerException.Data);
        }

        private static MapboxRouteProviderDependencyException CreateProviderDependencyException(
            Xeption innerException)
        {
            return new MapboxRouteProviderDependencyException(
                message: "Mapbox route provider dependency error occurred, contact support.",
                innerException,
                data: innerException.Data);
        }

        private static MapboxRouteProviderServiceException CreateProviderServiceException(
            Xeption innerException)
        {
            return new MapboxRouteProviderServiceException(
                message: "Mapbox route provider service error occurred, contact support.",
                innerException,
                data: innerException.Data);
        }
    }
}
