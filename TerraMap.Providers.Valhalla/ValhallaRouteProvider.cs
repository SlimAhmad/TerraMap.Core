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
using TerraMap.Providers.Valhalla.Brokers.Loggings;
using TerraMap.Providers.Valhalla.Brokers.Valhallas;
using TerraMap.Providers.Valhalla.Models.Configurations;
using TerraMap.Providers.Valhalla.Services.Foundations.ValhallaRoutes;

namespace TerraMap.Providers.Valhalla
{
    /// <summary>
    /// Gets routes from a Valhalla server that the app chooses.
    /// </summary>
    public sealed class ValhallaRouteProvider : IRouteProvider, IDisposable
    {
        private readonly ValhallaBroker valhallaBroker;
        private readonly IValhallaRouteService valhallaRouteService;

        /// <summary>
        /// Initializes a new instance of the <see cref="ValhallaRouteProvider"/> class.
        /// </summary>
        /// <param name="valhallaConfiguration">The server and app settings to use.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="valhallaConfiguration"/> is null.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when a required setting is missing.
        /// </exception>
        public ValhallaRouteProvider(ValhallaConfiguration valhallaConfiguration)
        {
            ArgumentNullException.ThrowIfNull(valhallaConfiguration);
            ArgumentException.ThrowIfNullOrWhiteSpace(valhallaConfiguration.Name);
            ArgumentException.ThrowIfNullOrWhiteSpace(valhallaConfiguration.ServerUrl);

            ILoggerFactory loggerFactory =
                valhallaConfiguration.LoggerFactory ?? NullLoggerFactory.Instance;

            this.valhallaBroker = new ValhallaBroker(valhallaConfiguration);

            this.valhallaRouteService = new ValhallaRouteService(
                this.valhallaBroker,
                loggingBroker: new LoggingBroker(loggerFactory.CreateLogger<LoggingBroker>()));

            Name = valhallaConfiguration.Name;
            Capabilities = CreateCapabilities(valhallaConfiguration);
        }

        internal ValhallaRouteProvider(IValhallaRouteService valhallaRouteService) =>
            this.valhallaRouteService = valhallaRouteService;

        /// <inheritdoc />
        public string Name { get; }

        /// <inheritdoc />
        public RouteCapabilities Capabilities { get; }

        /// <inheritdoc />
        public async ValueTask<List<Route>> GetRoutesAsync(
            RouteRequest routeRequest,
            CancellationToken cancellationToken = default)
        {
            return await this.valhallaRouteService.RetrieveRoutesAsync(routeRequest, cancellationToken);
        }

        /// <summary>
        /// Closes the connections to the server.
        /// </summary>
        public void Dispose() =>
            this.valhallaBroker?.Dispose();

        private static RouteCapabilities CreateCapabilities(ValhallaConfiguration valhallaConfiguration)
        {
            return new RouteCapabilities
            {
                Profiles =
                [
                    RouteProfile.Driving,
                    RouteProfile.Cycling,
                    RouteProfile.Walking,
                    RouteProfile.Trucking
                ],

                MaximumWaypointCount = valhallaConfiguration.MaximumWaypointCount,
                IsAlternativesSupported = true,
                Attribution = valhallaConfiguration.Attribution
            };
        }
    }
}
