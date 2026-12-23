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
using TerraMap.Abstractions.VoiceInstructions;
using TerraMap.Providers.Mapbox.Brokers.Loggings;
using TerraMap.Providers.Mapbox.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Brokers.Voices;
using TerraMap.Providers.Mapbox.Models.Configurations;
using TerraMap.Providers.Mapbox.Services.Foundations.MapboxTrips;
using TerraMap.Providers.Mapbox.Services.Foundations.VoiceInstructions;
using TerraMap.Providers.Mapbox.Services.Orchestrations.MapboxTrips;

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
            return this.mapboxTripOrchestrationService.StartTripAsync(navigationRequest, cancellationToken);
        }

        /// <inheritdoc />
        public ValueTask<NavigationProgress> GetNavigationProgressAsync(
            Guid navigationSessionId,
            CancellationToken cancellationToken = default)
        {
            return this.mapboxTripOrchestrationService.GuideTripByIdAsync(navigationSessionId, cancellationToken);
        }

        /// <inheritdoc />
        public ValueTask<NavigationSession> StopNavigationSessionAsync(
            Guid navigationSessionId,
            CancellationToken cancellationToken = default)
        {
            return this.mapboxTripOrchestrationService.StopTripByIdAsync(navigationSessionId, cancellationToken);
        }
    }
}