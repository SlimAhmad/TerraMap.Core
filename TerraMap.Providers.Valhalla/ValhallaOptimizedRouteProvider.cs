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
using TerraMap.Providers.Valhalla.Brokers.Loggings;
using TerraMap.Providers.Valhalla.Brokers.Valhallas;
using TerraMap.Providers.Valhalla.Models.Configurations;
using TerraMap.Providers.Valhalla.Models.Providers.Exceptions;
using TerraMap.Providers.Valhalla.Models.Services.Foundations.ValhallaOptimizedRoutes.Exceptions;
using TerraMap.Providers.Valhalla.Services.Foundations.ValhallaOptimizedRoutes;
using Xeptions;

namespace TerraMap.Providers.Valhalla
{
    /// <summary>
    /// Gets optimized routes from a Valhalla server that the app chooses.
    /// </summary>
    public sealed class ValhallaOptimizedRouteProvider : IOptimizedRouteProvider, IDisposable
    {
        private readonly ValhallaBroker valhallaBroker;
        private readonly IValhallaOptimizedRouteService valhallaOptimizedRouteService;

        /// <summary>
        /// Initializes a new instance of the <see cref="ValhallaOptimizedRouteProvider"/> class.
        /// </summary>
        /// <param name="valhallaConfiguration">The server and app settings to use.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="valhallaConfiguration"/> is null.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when a required setting is missing.
        /// </exception>
        public ValhallaOptimizedRouteProvider(ValhallaConfiguration valhallaConfiguration)
        {
            ArgumentNullException.ThrowIfNull(valhallaConfiguration);
            ArgumentException.ThrowIfNullOrWhiteSpace(valhallaConfiguration.Name);
            ArgumentException.ThrowIfNullOrWhiteSpace(valhallaConfiguration.ServerUrl);
            ArgumentException.ThrowIfNullOrWhiteSpace(valhallaConfiguration.UserAgent);

            ILoggerFactory loggerFactory =
                valhallaConfiguration.LoggerFactory ?? NullLoggerFactory.Instance;

            this.valhallaBroker = new ValhallaBroker(valhallaConfiguration);

            this.valhallaOptimizedRouteService = new ValhallaOptimizedRouteService(
                this.valhallaBroker,
                loggingBroker: new LoggingBroker(loggerFactory.CreateLogger<LoggingBroker>()));

            Name = valhallaConfiguration.Name;
            Capabilities = CreateCapabilities(valhallaConfiguration);
        }

        internal ValhallaOptimizedRouteProvider(IValhallaOptimizedRouteService valhallaOptimizedRouteService) =>
            this.valhallaOptimizedRouteService = valhallaOptimizedRouteService;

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
                return await this.valhallaOptimizedRouteService.RetrieveOptimizedRouteAsync(
                    optimizedRouteRequest,
                    cancellationToken);
            }
            catch (ValhallaOptimizedRouteValidationException valhallaOptimizedRouteValidationException)
            {
                throw CreateProviderValidationException(
                    valhallaOptimizedRouteValidationException.InnerException as Xeption);
            }
            catch (ValhallaOptimizedRouteDependencyValidationException
                valhallaOptimizedRouteDependencyValidationException)
            {
                throw CreateProviderValidationException(
                    valhallaOptimizedRouteDependencyValidationException.InnerException as Xeption);
            }
            catch (ValhallaOptimizedRouteDependencyException valhallaOptimizedRouteDependencyException)
            {
                throw CreateProviderDependencyException(
                    valhallaOptimizedRouteDependencyException.InnerException as Xeption);
            }
            catch (ValhallaOptimizedRouteServiceException valhallaOptimizedRouteServiceException)
            {
                throw CreateProviderServiceException(
                    valhallaOptimizedRouteServiceException.InnerException as Xeption);
            }
        }

        /// <summary>
        /// Closes the connections to the server.
        /// </summary>
        public void Dispose() =>
            this.valhallaBroker?.Dispose();

        private static OptimizedRouteCapabilities CreateCapabilities(ValhallaConfiguration valhallaConfiguration)
        {
            return new OptimizedRouteCapabilities
            {
                Profiles =
                [
                    RouteProfile.Driving,
                    RouteProfile.Cycling,
                    RouteProfile.Walking,
                    RouteProfile.Trucking
                ],

                // A round trip needs one more location for the way back.
                MaximumStopCount = valhallaConfiguration.MaximumWaypointCount - 1,
                Attribution = valhallaConfiguration.Attribution
            };
        }

        private static ValhallaOptimizedRouteProviderValidationException CreateProviderValidationException(
            Xeption innerException)
        {
            return new ValhallaOptimizedRouteProviderValidationException(
                message: "Valhalla optimized route provider validation error occurred, " +
                    "fix the errors and try again.",
                innerException,
                data: innerException.Data);
        }

        private static ValhallaOptimizedRouteProviderDependencyException CreateProviderDependencyException(
            Xeption innerException)
        {
            return new ValhallaOptimizedRouteProviderDependencyException(
                message: "Valhalla optimized route provider dependency error occurred, contact support.",
                innerException,
                data: innerException.Data);
        }

        private static ValhallaOptimizedRouteProviderServiceException CreateProviderServiceException(
            Xeption innerException)
        {
            return new ValhallaOptimizedRouteProviderServiceException(
                message: "Valhalla optimized route provider service error occurred, contact support.",
                innerException,
                data: innerException.Data);
        }
    }
}
