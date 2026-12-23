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
using TerraMap.Navigation.Models.Services.Foundations.Trips;

namespace TerraMap.Navigation.Services.Orchestrations.TripPlannings
{
    internal interface ITripPlanningOrchestrationService
    {
        ValueTask<Trip> StartTripAsync(
            Trip trip,
            CancellationToken cancellationToken = default);

        ValueTask<Trip> RerouteTripAsync(
            Trip trip,
            CancellationToken cancellationToken = default);

        ValueTask<Trip> StopTripByIdAsync(
            Guid tripId,
            CancellationToken cancellationToken = default);
    }
}
