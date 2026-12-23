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
using TerraMap.Abstractions.MatchedRoutes;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Mapbox.Brokers.Loggings;
using TerraMap.Providers.Mapbox.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Configurations;
using TerraMap.Providers.Mapbox.Models.Providers.Exceptions;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxMatchedRoutes.Exceptions;
using TerraMap.Providers.Mapbox.Services.Foundations.MapboxMatchedRoutes;
using Xeptions;

namespace TerraMap.Providers.Mapbox
{
    /// <summary>
    /// Gets the roads of recorded traces from Mapbox. Use it in desktop apps, on the web and on servers: in
    /// mobile apps, Mapbox's terms only allow its mobile SDKs. The terms also forbid storing the results.
    /// </summary>
    public sealed class MapboxMatchedRouteProvider : IMatchedRouteProvider, IDisposable
    {
        private readonly IDisposable mapboxBroker;
        private readonly IMapboxMatchedRouteService mapboxMatchedRouteService;

        /// <summary>
        /// Initializes a new instance of the <see cref="MapboxMatchedRouteProvider"/> class.
        /// </summary>
        /// <param name="mapboxConfiguration">The server and app settings to use.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="mapboxConfiguration"/> is null.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when a required setting is missing.
        /// </exception>
        public MapboxMatchedRouteProvider(MapboxConfiguration mapboxConfiguration)
            : this(mapboxConfiguration, CreateMapboxBroker(mapboxConfiguration))
        { }

        internal MapboxMatchedRouteProvider(MapboxConfiguration mapboxConfiguration, IMapboxBroker mapboxBroker)
        {
            ILoggerFactory loggerFactory =
                mapboxConfiguration.LoggerFactory ?? NullLoggerFactory.Instance;

            this.mapboxBroker = mapboxBroker as IDisposable;

            this.mapboxMatchedRouteService = new MapboxMatchedRouteService(
                mapboxBroker,
                loggingBroker: new LoggingBroker(loggerFactory.CreateLogger<LoggingBroker>()));

            Name = "Mapbox";
            Capabilities = CreateCapabilities(mapboxConfiguration);
        }

        internal MapboxMatchedRouteProvider(IMapboxMatchedRouteService mapboxMatchedRouteService) =>
            this.mapboxMatchedRouteService = mapboxMatchedRouteService;

        /// <inheritdoc />
        public string Name { get; }

        /// <inheritdoc />
        public MatchedRouteCapabilities Capabilities { get; }

        /// <inheritdoc />
        public async ValueTask<List<MatchedRoute>> GetMatchedRoutesAsync(
            MatchedRouteRequest matchedRouteRequest,
            CancellationToken cancellationToken = default)
        {
            try
            {
                return await this.mapboxMatchedRouteService.RetrieveMatchedRoutesAsync(
                    matchedRouteRequest,
                    cancellationToken);
            }
            catch (MapboxMatchedRouteValidationException mapboxMatchedRouteValidationException)
            {
                throw CreateProviderValidationException(
                    mapboxMatchedRouteValidationException.InnerException as Xeption);
            }
            catch (MapboxMatchedRouteDependencyValidationException mapboxMatchedRouteDependencyValidationException)
            {
                throw CreateProviderValidationException(
                    mapboxMatchedRouteDependencyValidationException.InnerException as Xeption);
            }
            catch (MapboxMatchedRouteDependencyException mapboxMatchedRouteDependencyException)
            {
                throw CreateProviderDependencyException(
                    mapboxMatchedRouteDependencyException.InnerException as Xeption);
            }
            catch (MapboxMatchedRouteServiceException mapboxMatchedRouteServiceException)
            {
                throw CreateProviderServiceException(
                    mapboxMatchedRouteServiceException.InnerException as Xeption);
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

        private static MatchedRouteCapabilities CreateCapabilities(MapboxConfiguration mapboxConfiguration)
        {
            return new MatchedRouteCapabilities
            {
                Profiles = [RouteProfile.Driving, RouteProfile.Cycling, RouteProfile.Walking],
                MaximumPointCount = 100,
                Attribution = mapboxConfiguration.Attribution
            };
        }

        private static MapboxMatchedRouteProviderValidationException CreateProviderValidationException(
            Xeption innerException)
        {
            return new MapboxMatchedRouteProviderValidationException(
                message: "Mapbox matched route provider validation error occurred, fix the errors and try again.",
                innerException,
                data: innerException.Data);
        }

        private static MapboxMatchedRouteProviderDependencyException CreateProviderDependencyException(
            Xeption innerException)
        {
            return new MapboxMatchedRouteProviderDependencyException(
                message: "Mapbox matched route provider dependency error occurred, contact support.",
                innerException,
                data: innerException.Data);
        }

        private static MapboxMatchedRouteProviderServiceException CreateProviderServiceException(
            Xeption innerException)
        {
            return new MapboxMatchedRouteProviderServiceException(
                message: "Mapbox matched route provider service error occurred, contact support.",
                innerException,
                data: innerException.Data);
        }
    }
}
