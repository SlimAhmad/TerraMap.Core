// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Navigation.Brokers.Loggings;
using TerraMap.Navigation.Models.Services.Foundations.Trips;
using TerraMap.Navigation.Models.Services.Orchestrations.TripPlannings.Exceptions;
using TerraMap.Navigation.Services.Orchestrations.TripGuidances;
using TerraMap.Navigation.Services.Orchestrations.TripPlannings;

namespace TerraMap.Navigation.Services.Coordinations.Trips
{
    internal partial class TripCoordinationService : ITripCoordinationService
    {
        private readonly ITripGuidanceOrchestrationService tripGuidanceOrchestrationService;
        private readonly ITripPlanningOrchestrationService tripPlanningOrchestrationService;
        private readonly ILoggingBroker loggingBroker;

        public TripCoordinationService(
            ITripGuidanceOrchestrationService tripGuidanceOrchestrationService,
            ITripPlanningOrchestrationService tripPlanningOrchestrationService,
            ILoggingBroker loggingBroker)
        {
            this.tripGuidanceOrchestrationService = tripGuidanceOrchestrationService;
            this.tripPlanningOrchestrationService = tripPlanningOrchestrationService;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<Trip> StartTripAsync(
            Trip trip,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            trip.Location = await this.tripGuidanceOrchestrationService.RetrieveLocationAsync(
                new LocationRequest(),
                cancellationToken);

            return await this.tripPlanningOrchestrationService.StartTripAsync(trip, cancellationToken);
        }, cancellationToken);

        public ValueTask<Trip> AdvanceTripByIdAsync(
            Guid tripId,
            CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
