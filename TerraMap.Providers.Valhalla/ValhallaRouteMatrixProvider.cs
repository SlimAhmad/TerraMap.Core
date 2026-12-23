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
using TerraMap.Providers.Valhalla.Brokers.Loggings;
using TerraMap.Providers.Valhalla.Brokers.Valhallas;
using TerraMap.Providers.Valhalla.Models.Configurations;
using TerraMap.Providers.Valhalla.Models.Providers.Exceptions;
using TerraMap.Providers.Valhalla.Models.Services.Foundations.ValhallaRouteMatrices.Exceptions;
using TerraMap.Providers.Valhalla.Services.Foundations.ValhallaRouteMatrices;
using Xeptions;

namespace TerraMap.Providers.Valhalla
{
    /// <summary>
    /// Gets route matrices from a Valhalla server that the app chooses.
    /// </summary>
    public sealed class ValhallaRouteMatrixProvider : IRouteMatrixProvider, IDisposable
    {
        private readonly ValhallaBroker valhallaBroker;
        private readonly IValhallaRouteMatrixService valhallaRouteMatrixService;

        /// <summary>
        /// Initializes a new instance of the <see cref="ValhallaRouteMatrixProvider"/> class.
        /// </summary>
        /// <param name="valhallaConfiguration">The server and app settings to use.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="valhallaConfiguration"/> is null.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when a required setting is missing.
        /// </exception>
        public ValhallaRouteMatrixProvider(ValhallaConfiguration valhallaConfiguration)
        {
            ArgumentNullException.ThrowIfNull(valhallaConfiguration);
            ArgumentException.ThrowIfNullOrWhiteSpace(valhallaConfiguration.Name);
            ArgumentException.ThrowIfNullOrWhiteSpace(valhallaConfiguration.UserAgent);
            ArgumentException.ThrowIfNullOrWhiteSpace(valhallaConfiguration.ServerUrl);

            ILoggerFactory loggerFactory =
                valhallaConfiguration.LoggerFactory ?? NullLoggerFactory.Instance;

            this.valhallaBroker = new ValhallaBroker(valhallaConfiguration);

            this.valhallaRouteMatrixService = new ValhallaRouteMatrixService(
                this.valhallaBroker,
                loggingBroker: new LoggingBroker(loggerFactory.CreateLogger<LoggingBroker>()));

            Name = valhallaConfiguration.Name;
            Capabilities = CreateCapabilities(valhallaConfiguration);
        }

        internal ValhallaRouteMatrixProvider(IValhallaRouteMatrixService valhallaRouteMatrixService) =>
            this.valhallaRouteMatrixService = valhallaRouteMatrixService;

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
                return await this.valhallaRouteMatrixService.RetrieveRouteMatrixAsync(
                    routeMatrixRequest,
                    cancellationToken);
            }
            catch (ValhallaRouteMatrixValidationException valhallaRouteMatrixValidationException)
            {
                throw CreateProviderValidationException(
                    valhallaRouteMatrixValidationException.InnerException as Xeption);
            }
            catch (ValhallaRouteMatrixDependencyValidationException valhallaRouteMatrixDependencyValidationException)
            {
                throw CreateProviderValidationException(
                    valhallaRouteMatrixDependencyValidationException.InnerException as Xeption);
            }
            catch (ValhallaRouteMatrixDependencyException valhallaRouteMatrixDependencyException)
            {
                throw CreateProviderDependencyException(
                    valhallaRouteMatrixDependencyException.InnerException as Xeption);
            }
            catch (ValhallaRouteMatrixServiceException valhallaRouteMatrixServiceException)
            {
                throw CreateProviderServiceException(
                    valhallaRouteMatrixServiceException.InnerException as Xeption);
            }
        }

        /// <summary>
        /// Closes the connections to the server.
        /// </summary>
        public void Dispose() =>
            this.valhallaBroker?.Dispose();

        private static RouteMatrixCapabilities CreateCapabilities(ValhallaConfiguration valhallaConfiguration)
        {
            return new RouteMatrixCapabilities
            {
                Profiles =
                [
                    RouteProfile.Driving,
                    RouteProfile.Cycling,
                    RouteProfile.Walking,
                    RouteProfile.Trucking
                ],

                MaximumCoordinateCount = valhallaConfiguration.MaximumMatrixCoordinateCount,
                VehicleLimits = ValhallaRouteMappings.CreateVehicleLimits(),
                Attribution = valhallaConfiguration.Attribution
            };
        }

        private static ValhallaRouteMatrixProviderValidationException CreateProviderValidationException(
            Xeption innerException)
        {
            return new ValhallaRouteMatrixProviderValidationException(
                message: "Valhalla route matrix provider validation error occurred, fix the errors and try again.",
                innerException,
                data: innerException.Data);
        }

        private static ValhallaRouteMatrixProviderDependencyException CreateProviderDependencyException(
            Xeption innerException)
        {
            return new ValhallaRouteMatrixProviderDependencyException(
                message: "Valhalla route matrix provider dependency error occurred, contact support.",
                innerException,
                data: innerException.Data);
        }

        private static ValhallaRouteMatrixProviderServiceException CreateProviderServiceException(
            Xeption innerException)
        {
            return new ValhallaRouteMatrixProviderServiceException(
                message: "Valhalla route matrix provider service error occurred, contact support.",
                innerException,
                data: innerException.Data);
        }
    }
}
