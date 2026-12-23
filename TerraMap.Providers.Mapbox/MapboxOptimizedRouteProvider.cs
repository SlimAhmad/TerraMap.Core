// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using TerraMap.Abstractions.OptimizedRoutes;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Mapbox.Brokers.Loggings;
using TerraMap.Providers.Mapbox.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Configurations;
using TerraMap.Providers.Mapbox.Models.Providers.Exceptions;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxOptimizedRoutes.Exceptions;
using TerraMap.Providers.Mapbox.Services.Foundations.MapboxOptimizedRoutes;
using Xeptions;

namespace TerraMap.Providers.Mapbox
{
    /// <summary>
    /// Gets optimized routes from Mapbox. Use it in desktop apps, on the web and on servers: in mobile apps,
    /// Mapbox's terms only allow its mobile SDKs. The terms also forbid storing the results.
    /// </summary>
    public sealed class MapboxOptimizedRouteProvider : IOptimizedRouteProvider, IDisposable
    {
        private const int MaximumStopCount = 12;

        private readonly MapboxBroker mapboxBroker;
        private readonly IMapboxOptimizedRouteService mapboxOptimizedRouteService;

        /// <summary>
        /// Initializes a new instance of the <see cref="MapboxOptimizedRouteProvider"/> class.
        /// </summary>
        /// <param name="mapboxConfiguration">The server and app settings to use.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="mapboxConfiguration"/> is null.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when a required setting is missing.
        /// </exception>
        public MapboxOptimizedRouteProvider(MapboxConfiguration mapboxConfiguration)
        {
            ArgumentNullException.ThrowIfNull(mapboxConfiguration);
            ArgumentException.ThrowIfNullOrWhiteSpace(mapboxConfiguration.AccessToken);
            ArgumentException.ThrowIfNullOrWhiteSpace(mapboxConfiguration.BaseUrl);
            AccessTokenRules.ThrowIfSecret(mapboxConfiguration.AccessToken);

            ILoggerFactory loggerFactory =
                mapboxConfiguration.LoggerFactory ?? NullLoggerFactory.Instance;

            this.mapboxBroker = new MapboxBroker(mapboxConfiguration);

            this.mapboxOptimizedRouteService = new MapboxOptimizedRouteService(
                this.mapboxBroker,
                loggingBroker: new LoggingBroker(loggerFactory.CreateLogger<LoggingBroker>()));

            Name = "Mapbox";
            Capabilities = CreateCapabilities(mapboxConfiguration);
        }

        internal MapboxOptimizedRouteProvider(IMapboxOptimizedRouteService mapboxOptimizedRouteService) =>
            this.mapboxOptimizedRouteService = mapboxOptimizedRouteService;

        /// <inheritdoc />
        public string Name { get; }

        /// <inheritdoc />
        public OptimizedRouteCapabilities Capabilities { get; }

        /// <inheritdoc />
        public async ValueTask<OptimizedRoute> GetOptimizedRouteAsync(
            OptimizedRouteRequest optimizedRouteRequest,
            CancellationToken cancellationToken = default)
        {
            try
            {
                return await this.mapboxOptimizedRouteService.RetrieveOptimizedRouteAsync(
                    optimizedRouteRequest,
                    cancellationToken);
            }
            catch (MapboxOptimizedRouteValidationException mapboxOptimizedRouteValidationException)
            {
                throw CreateProviderValidationException(
                    mapboxOptimizedRouteValidationException.InnerException as Xeption);
            }
            catch (MapboxOptimizedRouteDependencyValidationException
                mapboxOptimizedRouteDependencyValidationException)
            {
                throw CreateProviderValidationException(
                    mapboxOptimizedRouteDependencyValidationException.InnerException as Xeption);
            }
            catch (MapboxOptimizedRouteDependencyException mapboxOptimizedRouteDependencyException)
            {
                throw CreateProviderDependencyException(
                    mapboxOptimizedRouteDependencyException.InnerException as Xeption);
            }
            catch (MapboxOptimizedRouteServiceException mapboxOptimizedRouteServiceException)
            {
                throw CreateProviderServiceException(
                    mapboxOptimizedRouteServiceException.InnerException as Xeption);
            }
        }

        /// <summary>
        /// Closes the connections to the server.
        /// </summary>
        public void Dispose() =>
            this.mapboxBroker?.Dispose();

        private static OptimizedRouteCapabilities CreateCapabilities(MapboxConfiguration mapboxConfiguration)
        {
            return new OptimizedRouteCapabilities
            {
                Profiles = [RouteProfile.Driving, RouteProfile.Cycling, RouteProfile.Walking],
                MaximumStopCount = MaximumStopCount,
                Attribution = mapboxConfiguration.Attribution
            };
        }

        private static MapboxOptimizedRouteProviderValidationException CreateProviderValidationException(
            Xeption innerException)
        {
            return new MapboxOptimizedRouteProviderValidationException(
                message: "Mapbox optimized route provider validation error occurred, " +
                    "fix the errors and try again.",
                innerException,
                data: innerException.Data);
        }

        private static MapboxOptimizedRouteProviderDependencyException CreateProviderDependencyException(
            Xeption innerException)
        {
            return new MapboxOptimizedRouteProviderDependencyException(
                message: "Mapbox optimized route provider dependency error occurred, contact support.",
                innerException,
                data: innerException.Data);
        }

        private static MapboxOptimizedRouteProviderServiceException CreateProviderServiceException(
            Xeption innerException)
        {
            return new MapboxOptimizedRouteProviderServiceException(
                message: "Mapbox optimized route provider service error occurred, contact support.",
                innerException,
                data: innerException.Data);
        }
    }
}
