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
using TerraMap.Providers.Mapbox.Services.Foundations.MapboxMatchedRoutes;

namespace TerraMap.Providers.Mapbox
{
    /// <summary>
    /// Gets the roads of recorded traces from Mapbox. Use it in desktop apps, on the web and on servers: in mobile apps,
    /// Mapbox's terms only allow its mobile SDKs. The terms also forbid storing the results.
    /// </summary>
    public sealed class MapboxMatchedRouteProvider : IMatchedRouteProvider, IDisposable
    {
        private readonly MapboxBroker mapboxBroker;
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
        {
            ArgumentNullException.ThrowIfNull(mapboxConfiguration);
            ArgumentException.ThrowIfNullOrWhiteSpace(mapboxConfiguration.AccessToken);
            ArgumentException.ThrowIfNullOrWhiteSpace(mapboxConfiguration.BaseUrl);
            AccessTokenRules.ThrowIfSecret(mapboxConfiguration.AccessToken);

            ILoggerFactory loggerFactory =
                mapboxConfiguration.LoggerFactory ?? NullLoggerFactory.Instance;

            this.mapboxBroker = new MapboxBroker(mapboxConfiguration);

            this.mapboxMatchedRouteService = new MapboxMatchedRouteService(
                this.mapboxBroker,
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
            return await this.mapboxMatchedRouteService.RetrieveMatchedRoutesAsync(
                matchedRouteRequest,
                cancellationToken);
        }

        /// <summary>
        /// Closes the connections to the server.
        /// </summary>
        public void Dispose() =>
            this.mapboxBroker?.Dispose();

        private static MatchedRouteCapabilities CreateCapabilities(MapboxConfiguration mapboxConfiguration)
        {
            return new MatchedRouteCapabilities
            {
                Profiles = [RouteProfile.Driving, RouteProfile.Cycling, RouteProfile.Walking],
                MaximumPointCount = 100,
                Attribution = mapboxConfiguration.Attribution
            };
        }
    }
}
