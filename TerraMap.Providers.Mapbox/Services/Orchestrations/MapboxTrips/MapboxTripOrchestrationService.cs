// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.VoiceInstructions;
using TerraMap.Providers.Mapbox.Brokers.Loggings;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxTrips;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.VoiceInstructions.Exceptions;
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
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            MapboxTripUpdate mapboxTripUpdate =
                await this.mapboxTripService.RetrieveTripUpdateByIdAsync(tripId, cancellationToken);

            if (mapboxTripUpdate.VoiceInstruction is not null)
            {
                await SpeakVoiceInstructionAsync(mapboxTripUpdate.VoiceInstruction, cancellationToken);
            }

            return mapboxTripUpdate.Progress;
        }, cancellationToken);

        public ValueTask<NavigationSession> StopTripByIdAsync(
            Guid tripId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.mapboxTripService.StopTripByIdAsync(tripId, cancellationToken);
        }, cancellationToken);

        // A trip goes on when its voice fails. The voice service has logged the failure by then.
        private async ValueTask SpeakVoiceInstructionAsync(
            VoiceInstruction voiceInstruction,
            CancellationToken cancellationToken)
        {
            try
            {
                await this.voiceInstructionService.SpeakVoiceInstructionAsync(
                    voiceInstruction,
                    cancellationToken);
            }
            catch (Exception exception)
                when (exception is VoiceInstructionValidationException
                    or VoiceInstructionDependencyValidationException
                    or VoiceInstructionDependencyException
                    or VoiceInstructionServiceException)
            { }
        }
    }
}
