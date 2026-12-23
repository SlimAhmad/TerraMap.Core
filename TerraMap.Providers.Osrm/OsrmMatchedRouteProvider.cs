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
using TerraMap.Providers.Osrm.Brokers.Loggings;
using TerraMap.Providers.Osrm.Brokers.Osrms;
using TerraMap.Providers.Osrm.Models.Configurations;
using TerraMap.Providers.Osrm.Models.Providers.Exceptions;
using TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmMatchedRoutes.Exceptions;
using TerraMap.Providers.Osrm.Services.Foundations.OsrmMatchedRoutes;
using Xeptions;

namespace TerraMap.Providers.Osrm
{
    /// <summary>
    /// Matches recorded traces to roads with an OSRM server that the app chooses.
    /// </summary>
    public sealed class OsrmMatchedRouteProvider : IMatchedRouteProvider, IDisposable
    {
        private readonly OsrmBroker osrmBroker;
        private readonly IOsrmMatchedRouteService osrmMatchedRouteService;

        /// <summary>
        /// Initializes a new instance of the <see cref="OsrmMatchedRouteProvider"/> class.
        /// </summary>
        /// <param name="osrmConfiguration">The server and app settings to use.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="osrmConfiguration"/> is null.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when a required setting is missing.
        /// </exception>
        public OsrmMatchedRouteProvider(OsrmConfiguration osrmConfiguration)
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

            this.osrmMatchedRouteService = new OsrmMatchedRouteService(
                this.osrmBroker,
                loggingBroker: new LoggingBroker(loggerFactory.CreateLogger<LoggingBroker>()));

            Name = osrmConfiguration.Name;
            Capabilities = CreateCapabilities(osrmConfiguration);
        }

        internal OsrmMatchedRouteProvider(IOsrmMatchedRouteService osrmMatchedRouteService) =>
            this.osrmMatchedRouteService = osrmMatchedRouteService;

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
                return await this.osrmMatchedRouteService.RetrieveMatchedRoutesAsync(
                    matchedRouteRequest,
                    cancellationToken);
            }
            catch (OsrmMatchedRouteValidationException osrmMatchedRouteValidationException)
            {
                throw CreateProviderValidationException(
                    osrmMatchedRouteValidationException.InnerException as Xeption);
            }
            catch (OsrmMatchedRouteDependencyValidationException osrmMatchedRouteDependencyValidationException)
            {
                throw CreateProviderValidationException(
                    osrmMatchedRouteDependencyValidationException.InnerException as Xeption);
            }
            catch (OsrmMatchedRouteDependencyException osrmMatchedRouteDependencyException)
            {
                throw CreateProviderDependencyException(
                    osrmMatchedRouteDependencyException.InnerException as Xeption);
            }
            catch (OsrmMatchedRouteServiceException osrmMatchedRouteServiceException)
            {
                throw CreateProviderServiceException(
                    osrmMatchedRouteServiceException.InnerException as Xeption);
            }
        }

        /// <summary>
        /// Closes the connections to the server.
        /// </summary>
        public void Dispose() =>
            this.osrmBroker?.Dispose();

        private static MatchedRouteCapabilities CreateCapabilities(OsrmConfiguration osrmConfiguration)
        {
            return new MatchedRouteCapabilities
            {
                Profiles = [.. osrmConfiguration.ServerUrls.Keys],
                MaximumPointCount = osrmConfiguration.MaximumTracePointCount,
                Attribution = osrmConfiguration.Attribution
            };
        }

        private static OsrmMatchedRouteProviderValidationException CreateProviderValidationException(
            Xeption innerException)
        {
            return new OsrmMatchedRouteProviderValidationException(
                message: "OSRM matched route provider validation error occurred, fix the errors and try again.",
                innerException,
                data: innerException.Data);
        }

        private static OsrmMatchedRouteProviderDependencyException CreateProviderDependencyException(
            Xeption innerException)
        {
            return new OsrmMatchedRouteProviderDependencyException(
                message: "OSRM matched route provider dependency error occurred, contact support.",
                innerException,
                data: innerException.Data);
        }

        private static OsrmMatchedRouteProviderServiceException CreateProviderServiceException(
            Xeption innerException)
        {
            return new OsrmMatchedRouteProviderServiceException(
                message: "OSRM matched route provider service error occurred, contact support.",
                innerException,
                data: innerException.Data);
        }
    }
}
