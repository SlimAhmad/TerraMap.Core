// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Routes;
using TerraMap.Navigation.Brokers.Loggings;
using TerraMap.Navigation.Models.Services.Foundations.Trips;
using TerraMap.Navigation.Services.Processings.Routes;
using TerraMap.Navigation.Services.Processings.Trips;

namespace TerraMap.Navigation.Services.Orchestrations.TripPlannings
{
    internal partial class TripPlanningOrchestrationService : ITripPlanningOrchestrationService
    {
        private readonly IRouteProcessingService routeProcessingService;
        private readonly ITripProcessingService tripProcessingService;
        private readonly ILoggingBroker loggingBroker;

        public TripPlanningOrchestrationService(
            IRouteProcessingService routeProcessingService,
            ITripProcessingService tripProcessingService,
            ILoggingBroker loggingBroker)
        {
            this.routeProcessingService = routeProcessingService;
            this.tripProcessingService = tripProcessingService;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<Trip> StartTripAsync(
            Trip trip,
            CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
