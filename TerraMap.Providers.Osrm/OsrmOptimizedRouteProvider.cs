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
using TerraMap.Providers.Osrm.Brokers.Loggings;
using TerraMap.Providers.Osrm.Brokers.Osrms;
using TerraMap.Providers.Osrm.Models.Configurations;
using TerraMap.Providers.Osrm.Models.Providers.Exceptions;
using TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmOptimizedRoutes.Exceptions;
using TerraMap.Providers.Osrm.Services.Foundations.OsrmOptimizedRoutes;
using Xeptions;

namespace TerraMap.Providers.Osrm
{
    /// <summary>
    /// Gets optimized routes from an OSRM server that the app chooses. OSRM gives no instructions, so it ignores
    /// the language of a request.
    /// </summary>
    public sealed class OsrmOptimizedRouteProvider : IOptimizedRouteProvider, IDisposable
    {
        private readonly OsrmBroker osrmBroker;
        private readonly IOsrmOptimizedRouteService osrmOptimizedRouteService;

        /// <summary>
        /// Initializes a new instance of the <see cref="OsrmOptimizedRouteProvider"/> class.
        /// </summary>
        /// <param name="osrmConfiguration">The server and app settings to use.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="osrmConfiguration"/> is null.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when a required setting is missing.
        /// </exception>
        public OsrmOptimizedRouteProvider(OsrmConfiguration osrmConfiguration)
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

            this.osrmOptimizedRouteService = new OsrmOptimizedRouteService(
                this.osrmBroker,
                loggingBroker: new LoggingBroker(loggerFactory.CreateLogger<LoggingBroker>()));

            Name = osrmConfiguration.Name;
            Capabilities = CreateCapabilities(osrmConfiguration);
        }

        internal OsrmOptimizedRouteProvider(IOsrmOptimizedRouteService osrmOptimizedRouteService) =>
            this.osrmOptimizedRouteService = osrmOptimizedRouteService;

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
                return await this.osrmOptimizedRouteService.RetrieveOptimizedRouteAsync(
                    optimizedRouteRequest,
                    cancellationToken);
            }
            catch (OsrmOptimizedRouteValidationException osrmOptimizedRouteValidationException)
            {
                throw CreateProviderValidationException(
                    osrmOptimizedRouteValidationException.InnerException as Xeption);
            }
            catch (OsrmOptimizedRouteDependencyValidationException
                osrmOptimizedRouteDependencyValidationException)
            {
                throw CreateProviderValidationException(
                    osrmOptimizedRouteDependencyValidationException.InnerException as Xeption);
            }
            catch (OsrmOptimizedRouteDependencyException osrmOptimizedRouteDependencyException)
            {
                throw CreateProviderDependencyException(
                    osrmOptimizedRouteDependencyException.InnerException as Xeption);
            }
            catch (OsrmOptimizedRouteServiceException osrmOptimizedRouteServiceException)
            {
                throw CreateProviderServiceException(
                    osrmOptimizedRouteServiceException.InnerException as Xeption);
            }
        }

        /// <summary>
        /// Closes the connections to the server.
        /// </summary>
        public void Dispose() =>
            this.osrmBroker?.Dispose();

        private static OptimizedRouteCapabilities CreateCapabilities(OsrmConfiguration osrmConfiguration)
        {
            return new OptimizedRouteCapabilities
            {
                Profiles = [.. osrmConfiguration.ServerUrls.Keys],
                MaximumStopCount = osrmConfiguration.MaximumTripStopCount,
                Attribution = osrmConfiguration.Attribution
            };
        }

        private static OsrmOptimizedRouteProviderValidationException CreateProviderValidationException(
            Xeption innerException)
        {
            return new OsrmOptimizedRouteProviderValidationException(
                message: "OSRM optimized route provider validation error occurred, fix the errors and try again.",
                innerException,
                data: innerException.Data);
        }

        private static OsrmOptimizedRouteProviderDependencyException CreateProviderDependencyException(
            Xeption innerException)
        {
            return new OsrmOptimizedRouteProviderDependencyException(
                message: "OSRM optimized route provider dependency error occurred, contact support.",
                innerException,
                data: innerException.Data);
        }

        private static OsrmOptimizedRouteProviderServiceException CreateProviderServiceException(
            Xeption innerException)
        {
            return new OsrmOptimizedRouteProviderServiceException(
                message: "OSRM optimized route provider service error occurred, contact support.",
                innerException,
                data: innerException.Data);
        }
    }
}
