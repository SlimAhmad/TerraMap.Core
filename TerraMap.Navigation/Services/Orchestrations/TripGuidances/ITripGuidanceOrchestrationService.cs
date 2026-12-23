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
using TerraMap.Navigation.Models.Services.Foundations.Trips;

namespace TerraMap.Navigation.Services.Orchestrations.TripGuidances
{
    internal interface ITripGuidanceOrchestrationService
    {
        ValueTask<Location> RetrieveLocationAsync(
            LocationRequest locationRequest,
            CancellationToken cancellationToken = default);

        ValueTask<Trip> GuideTripByIdAsync(
            Guid tripId,
            CancellationToken cancellationToken = default);
    }
}
