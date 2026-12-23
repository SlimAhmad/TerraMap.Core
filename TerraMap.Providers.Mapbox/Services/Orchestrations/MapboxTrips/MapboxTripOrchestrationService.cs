// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Providers.Mapbox.Brokers.Loggings;
using TerraMap.Providers.Mapbox.Services.Foundations.MapboxTrips;
using TerraMap.Providers.Mapbox.Services.Foundations.VoiceInstructions;

namespace TerraMap.Providers.Mapbox.Services.Orchestrations.MapboxTrips
{
    internal partial class MapboxTripOrchestrationService : IMapboxTripOrchestrationService
    {
        private readonly IMapboxTripService mapboxTripService;
        private readonly IVoiceInstructionService voiceInstructionService;
        private readonly ILoggingBroker loggingBroker;

        public MapboxTripOrchestrationService(
            IMapboxTripService mapboxTripService,
            IVoiceInstructionService voiceInstructionService,
            ILoggingBroker loggingBroker)
        {
            this.mapboxTripService = mapboxTripService;
            this.voiceInstructionService = voiceInstructionService;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<NavigationSession> StartTripAsync(
            NavigationRequest navigationRequest,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.mapboxTripService.StartTripAsync(navigationRequest, cancellationToken);
        }, cancellationToken);

        public ValueTask<NavigationProgress> GuideTripByIdAsync(
            Guid tripId,
            CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public ValueTask<NavigationSession> StopTripByIdAsync(
            Guid tripId,
            CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}