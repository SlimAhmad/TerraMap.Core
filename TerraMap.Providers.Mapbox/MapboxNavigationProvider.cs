// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.Routes;
using TerraMap.Abstractions.VoiceInstructions;
using TerraMap.Providers.Mapbox.Brokers.Loggings;
using TerraMap.Providers.Mapbox.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Brokers.Voices;
using TerraMap.Providers.Mapbox.Models.Configurations;
using TerraMap.Providers.Mapbox.Models.Providers.Exceptions;
using TerraMap.Providers.Mapbox.Models.Services.Orchestrations.MapboxTrips.Exceptions;
using TerraMap.Providers.Mapbox.Services.Foundations.MapboxTrips;
using TerraMap.Providers.Mapbox.Services.Foundations.VoiceInstructions;
using TerraMap.Providers.Mapbox.Services.Orchestrations.MapboxTrips;
using Xeptions;

namespace TerraMap.Providers.Mapbox
{
    /// <summary>
    /// Provides turn-by-turn navigation from Mapbox's mobile navigation SDK, so a platform package
    /// such as TerraMap.Providers.Mapbox.Android creates it. One trip runs at a time. Mapbox plans the
    /// route itself, so it doesn't follow the route in a request. Its terms forbid storing the results.
    /// </summary>
    public sealed class MapboxNavigationProvider : INavigationProvider
    {
        private readonly IMapboxTripOrchestrationService mapboxTripOrchestrationService;

        internal MapboxNavigationProvider(
            MapboxConfiguration mapboxConfiguration,
            IVoiceProvider voiceProvider,
            IMapboxTripBroker mapboxTripBroker)
        {
            ILoggerFactory loggerFactory =
                mapboxConfiguration.LoggerFactory ?? NullLoggerFactory.Instance;

            var loggingBroker = new LoggingBroker(loggerFactory.CreateLogger<LoggingBroker>());

            IVoiceBroker voiceBroker = voiceProvider is null
                ? new SilentVoiceBroker()
                : new VoiceBroker(voiceProvider);

            this.mapboxTripOrchestrationService = new MapboxTripOrchestrationService(
                new MapboxTripService(mapboxTripBroker, loggingBroker),
                new VoiceInstructionService(voiceBroker, loggingBroker),
                loggingBroker);

            Name = "Mapbox";
            Capabilities = CreateCapabilities(mapboxConfiguration, voiceProvider);
        }

        internal MapboxNavigationProvider(IMapboxTripOrchestrationService mapboxTripOrchestrationService) =>
            this.mapboxTripOrchestrationService = mapboxTripOrchestrationService;

        /// <inheritdoc />
        public string Name { get; }

        /// <inheritdoc />
        public NavigationCapabilities Capabilities { get; }

        /// <inheritdoc />
        public ValueTask<NavigationSession> StartNavigationSessionAsync(
            NavigationRequest navigationRequest,
            CancellationToken cancellationToken = default)
        {
            return TryCatch(() =>
                this.mapboxTripOrchestrationService.StartTripAsync(navigationRequest, cancellationToken));
        }

        /// <inheritdoc />
        public ValueTask<NavigationProgress> GetNavigationProgressAsync(
            Guid navigationSessionId,
            CancellationToken cancellationToken = default)
        {
            return TryCatch(() =>
                this.mapboxTripOrchestrationService.GuideTripByIdAsync(navigationSessionId, cancellationToken));
        }

        /// <inheritdoc />
        public ValueTask<NavigationSession> StopNavigationSessionAsync(
            Guid navigationSessionId,
            CancellationToken cancellationToken = default)
        {
            return TryCatch(() =>
                this.mapboxTripOrchestrationService.StopTripByIdAsync(navigationSessionId, cancellationToken));
        }

        private static NavigationCapabilities CreateCapabilities(
            MapboxConfiguration mapboxConfiguration,
            IVoiceProvider voiceProvider)
        {
            return new NavigationCapabilities
            {
                Profiles = [RouteProfile.Driving, RouteProfile.Cycling, RouteProfile.Walking],
                IsVoiceSupported = voiceProvider is not null,
                Attribution = mapboxConfiguration.Attribution
            };
        }

        private static async ValueTask<T> TryCatch<T>(Func<ValueTask<T>> returningFunction)
        {
            try
            {
                return await returningFunction();
            }
            catch (MapboxTripOrchestrationDependencyValidationException
                mapboxTripOrchestrationDependencyValidationException)
            {
                throw CreateProviderValidationException(
                    mapboxTripOrchestrationDependencyValidationException.InnerException as Xeption);
            }
            catch (MapboxTripOrchestrationDependencyException mapboxTripOrchestrationDependencyException)
            {
                throw CreateProviderDependencyException(
                    mapboxTripOrchestrationDependencyException.InnerException as Xeption);
            }
            catch (MapboxTripOrchestrationServiceException mapboxTripOrchestrationServiceException)
            {
                throw CreateProviderServiceException(
                    mapboxTripOrchestrationServiceException.InnerException as Xeption);
            }
        }

        private static MapboxNavigationProviderValidationException CreateProviderValidationException(
            Xeption innerException)
        {
            return new MapboxNavigationProviderValidationException(
                message: "Mapbox navigation provider validation error occurred, fix the errors and try again.",
                innerException,
                data: innerException.Data);
        }

        private static MapboxNavigationProviderDependencyException CreateProviderDependencyException(
            Xeption innerException)
        {
            return new MapboxNavigationProviderDependencyException(
                message: "Mapbox navigation provider dependency error occurred, contact support.",
                innerException,
                data: innerException.Data);
        }

        private static MapboxNavigationProviderServiceException CreateProviderServiceException(
            Xeption innerException)
        {
            return new MapboxNavigationProviderServiceException(
                message: "Mapbox navigation provider service error occurred, contact support.",
                innerException,
                data: innerException.Data);
        }
    }
}
