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
using TerraMap.Providers.Osrm.Brokers.Loggings;
using TerraMap.Providers.Osrm.Brokers.Osrms;
using TerraMap.Providers.Osrm.Models.Configurations;
using TerraMap.Providers.Osrm.Models.Providers.Exceptions;
using TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmRouteMatrices.Exceptions;
using TerraMap.Providers.Osrm.Services.Foundations.OsrmRouteMatrices;
using Xeptions;

namespace TerraMap.Providers.Osrm
{
    /// <summary>
    /// Gets route matrices from an OSRM server that the app chooses.
    /// </summary>
    public sealed class OsrmRouteMatrixProvider : IRouteMatrixProvider, IDisposable
    {
        private readonly OsrmBroker osrmBroker;
        private readonly IOsrmRouteMatrixService osrmRouteMatrixService;

        /// <summary>
        /// Initializes a new instance of the <see cref="OsrmRouteMatrixProvider"/> class.
        /// </summary>
        /// <param name="osrmConfiguration">The server and app settings to use.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="osrmConfiguration"/> is null.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when a required setting is missing.
        /// </exception>
        public OsrmRouteMatrixProvider(OsrmConfiguration osrmConfiguration)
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

            this.osrmRouteMatrixService = new OsrmRouteMatrixService(
                this.osrmBroker,
                loggingBroker: new LoggingBroker(loggerFactory.CreateLogger<LoggingBroker>()));

            Name = osrmConfiguration.Name;
            Capabilities = CreateCapabilities(osrmConfiguration);
        }

        internal OsrmRouteMatrixProvider(IOsrmRouteMatrixService osrmRouteMatrixService) =>
            this.osrmRouteMatrixService = osrmRouteMatrixService;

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
                return await this.osrmRouteMatrixService.RetrieveRouteMatrixAsync(
                    routeMatrixRequest,
                    cancellationToken);
            }
            catch (OsrmRouteMatrixValidationException osrmRouteMatrixValidationException)
            {
                throw CreateProviderValidationException(
                    osrmRouteMatrixValidationException.InnerException as Xeption);
            }
            catch (OsrmRouteMatrixDependencyValidationException osrmRouteMatrixDependencyValidationException)
            {
                throw CreateProviderValidationException(
                    osrmRouteMatrixDependencyValidationException.InnerException as Xeption);
            }
            catch (OsrmRouteMatrixDependencyException osrmRouteMatrixDependencyException)
            {
                throw CreateProviderDependencyException(
                    osrmRouteMatrixDependencyException.InnerException as Xeption);
            }
            catch (OsrmRouteMatrixServiceException osrmRouteMatrixServiceException)
            {
                throw CreateProviderServiceException(
                    osrmRouteMatrixServiceException.InnerException as Xeption);
            }
        }

        /// <summary>
        /// Closes the connections to the server.
        /// </summary>
        public void Dispose() =>
            this.osrmBroker?.Dispose();

        private static RouteMatrixCapabilities CreateCapabilities(OsrmConfiguration osrmConfiguration)
        {
            return new RouteMatrixCapabilities
            {
                Profiles = [.. osrmConfiguration.ServerUrls.Keys],
                MaximumCoordinateCount = osrmConfiguration.MaximumMatrixCoordinateCount,
                Attribution = osrmConfiguration.Attribution
            };
        }

        private static OsrmRouteMatrixProviderValidationException CreateProviderValidationException(
            Xeption innerException)
        {
            return new OsrmRouteMatrixProviderValidationException(
                message: "OSRM route matrix provider validation error occurred, fix the errors and try again.",
                innerException,
                data: innerException.Data);
        }

        private static OsrmRouteMatrixProviderDependencyException CreateProviderDependencyException(
            Xeption innerException)
        {
            return new OsrmRouteMatrixProviderDependencyException(
                message: "OSRM route matrix provider dependency error occurred, contact support.",
                innerException,
                data: innerException.Data);
        }

        private static OsrmRouteMatrixProviderServiceException CreateProviderServiceException(
            Xeption innerException)
        {
            return new OsrmRouteMatrixProviderServiceException(
                message: "OSRM route matrix provider service error occurred, contact support.",
                innerException,
                data: innerException.Data);
        }
    }
}
