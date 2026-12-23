// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.VoiceInstructions;
using TerraMap.Navigation.Brokers.Loggings;
using TerraMap.Navigation.Models.Services.Foundations.Trips;
using TerraMap.Navigation.Models.Services.Processings.VoiceInstructions.Exceptions;
using TerraMap.Navigation.Services.Processings.Locations;
using TerraMap.Navigation.Services.Processings.Trips;
using TerraMap.Navigation.Services.Processings.VoiceInstructions;

namespace TerraMap.Navigation.Services.Orchestrations.TripGuidances
{
    internal partial class TripGuidanceOrchestrationService : ITripGuidanceOrchestrationService
    {
        private readonly ILocationProcessingService locationProcessingService;
        private readonly ITripProcessingService tripProcessingService;
        private readonly IVoiceInstructionProcessingService voiceInstructionProcessingService;
        private readonly ILoggingBroker loggingBroker;

        public TripGuidanceOrchestrationService(
            ILocationProcessingService locationProcessingService,
            ITripProcessingService tripProcessingService,
            IVoiceInstructionProcessingService voiceInstructionProcessingService,
            ILoggingBroker loggingBroker)
        {
            this.locationProcessingService = locationProcessingService;
            this.tripProcessingService = tripProcessingService;
            this.voiceInstructionProcessingService = voiceInstructionProcessingService;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<Location> RetrieveLocationAsync(
            LocationRequest locationRequest,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.locationProcessingService.RetrieveLocationAsync(
                locationRequest,
                cancellationToken);
        }, cancellationToken);

        public ValueTask<Trip> GuideTripByIdAsync(
            Guid tripId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            Trip trip =
                await this.tripProcessingService.RetrieveTripByIdAsync(tripId, cancellationToken);

            var locationRequest = new LocationRequest();
            locationRequest.RecordedAfter = trip.Location.RecordedAt;

            Location location =
                await this.locationProcessingService.RetrieveLocationAsync(
                    locationRequest,
                    cancellationToken);

            Trip advancedTrip =
                await this.tripProcessingService.AdvanceTripAsync(tripId, location, cancellationToken);

            await SpeakVoiceInstructionAsync(advancedTrip.VoiceInstruction, cancellationToken);

            return advancedTrip;
        }, cancellationToken);

        // A trip goes on when its voice fails. The voice services have logged the failure by then.
        private async ValueTask SpeakVoiceInstructionAsync(
            VoiceInstruction voiceInstruction,
            CancellationToken cancellationToken)
        {
            try
            {
                await this.voiceInstructionProcessingService.SpeakVoiceInstructionAsync(
                    voiceInstruction,
                    cancellationToken);
            }
            catch (Exception exception)
                when (exception is VoiceInstructionProcessingDependencyValidationException
                    or VoiceInstructionProcessingDependencyException
                    or VoiceInstructionProcessingServiceException)
            { }
        }
    }
}
