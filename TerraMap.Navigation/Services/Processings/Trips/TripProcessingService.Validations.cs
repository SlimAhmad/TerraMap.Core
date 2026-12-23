// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Routes;
using TerraMap.Navigation.Models.Services.Processings.Trips.Exceptions;

namespace TerraMap.Navigation.Services.Processings.Trips
{
    internal partial class TripProcessingService
    {
        private static void ValidateTripRoute(Route route)
        {
            if (route?.Path?.Coordinates is not { Count: > 0 })
            {
                throw new InvalidTripProcessingException(message: "Trip needs a route with a path.");
            }
        }
    }
}
