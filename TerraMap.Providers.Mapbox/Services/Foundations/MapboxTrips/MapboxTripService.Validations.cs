// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxTrips.Exceptions;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxTrips
{
    internal partial class MapboxTripService
    {
        private static void ValidateNavigationRequestIsNotNull(NavigationRequest navigationRequest)
        {
            if (navigationRequest is null)
            {
                throw new NullMapboxTripRequestException(message: "Mapbox trip request is null.");
            }
        }
    }
}