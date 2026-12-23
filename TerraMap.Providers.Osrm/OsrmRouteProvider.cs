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
using TerraMap.Providers.Osrm.Brokers.Loggings;
using TerraMap.Providers.Osrm.Brokers.Osrms;
using TerraMap.Providers.Osrm.Models.Configurations;
using TerraMap.Providers.Osrm.Models.Providers.Exceptions;
using TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmRoutes.Exceptions;
using TerraMap.Providers.Osrm.Services.Foundations.OsrmRoutes;
using Xeptions;

namespace TerraMap.Providers.Osrm
{
    /// <summary>
    /// Gets routes from an OSRM server that the app chooses.
    /// </summary>
    public sealed class OsrmRouteProvider : IRouteProvider, IDisposable
    {
        private readonly OsrmBroker osrmBroker;
        private readonly IOsrmRouteService osrmRouteService;

        /// <summary>
        /// Initializes a new instance of the <see cref="OsrmRouteProvider"/> class.
        /// </summary>
        /// <param name="osrmConfiguration">The server and app settings to use.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="osrmConfiguration"/> is null.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when a required setting is missing.
        /// </exception>
        public OsrmRouteProvider(OsrmConfiguration osrmConfiguration)
        {
            ArgumentNullException.ThrowIfNull(osrmConfiguration);
            ArgumentException.ThrowIfNullOrWhiteSpace(osrmConfiguration.Name);
            ArgumentException.ThrowIfNullOrWhiteSpace(osrmConfiguration.UserAgent);

            if (osrmConfiguration.ServerUrls is not { Count: > 0 })
            {
                throw new ArgumentException(
                    message: "At least one OSRM server is required.",
                    paramName: nameof(osrmConfiguration));
            }

            ILoggerFactory loggerFactory =
                osrmConfiguration.LoggerFactory ?? NullLoggerFactory.Instance;

            this.osrmBroker = new OsrmBroker(osrmConfiguration);

            this.osrmRouteService = new OsrmRouteService(
                this.osrmBroker,
                loggingBroker: new LoggingBroker(loggerFactory.CreateLogger<LoggingBroker>()));

            Name = osrmConfiguration.Name;
            Capabilities = CreateCapabilities(osrmConfiguration);
        }

        internal OsrmRouteProvider(IOsrmRouteService osrmRouteService) =>
            this.osrmRouteService = osrmRouteService;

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
                return await this.osrmRouteService.RetrieveRoutesAsync(routeRequest, cancellationToken);
            }
            catch (OsrmRouteValidationException osrmRouteValidationException)
            {
                throw CreateProviderValidationException(
                    osrmRouteValidationException.InnerException as Xeption);
            }
            catch (OsrmRouteDependencyValidationException osrmRouteDependencyValidationException)
            {
                throw CreateProviderValidationException(
                    osrmRouteDependencyValidationException.InnerException as Xeption);
            }
            catch (OsrmRouteDependencyException osrmRouteDependencyException)
            {
                throw CreateProviderDependencyException(
                    osrmRouteDependencyException.InnerException as Xeption);
            }
            catch (OsrmRouteServiceException osrmRouteServiceException)
            {
                throw CreateProviderServiceException(
                    osrmRouteServiceException.InnerException as Xeption);
            }
        }

        /// <summary>
        /// Closes the connections to the server.
        /// </summary>
        public void Dispose() =>
            this.osrmBroker?.Dispose();

        private static RouteCapabilities CreateCapabilities(OsrmConfiguration osrmConfiguration)
        {
            return new RouteCapabilities
            {
                Profiles = [.. osrmConfiguration.ServerUrls.Keys],
                MaximumWaypointCount = osrmConfiguration.MaximumWaypointCount,
                IsAlternativesSupported = true,
                Attribution = osrmConfiguration.Attribution
            };
        }

        private static OsrmRouteProviderValidationException CreateProviderValidationException(
            Xeption innerException)
        {
            return new OsrmRouteProviderValidationException(
                message: "OSRM route provider validation error occurred, fix the errors and try again.",
                innerException,
                data: innerException.Data);
        }

        private static OsrmRouteProviderDependencyException CreateProviderDependencyException(
            Xeption innerException)
        {
            return new OsrmRouteProviderDependencyException(
                message: "OSRM route provider dependency error occurred, contact support.",
                innerException,
                data: innerException.Data);
        }

        private static OsrmRouteProviderServiceException CreateProviderServiceException(
            Xeption innerException)
        {
            return new OsrmRouteProviderServiceException(
                message: "OSRM route provider service error occurred, contact support.",
                innerException,
                data: innerException.Data);
        }
    }
}
