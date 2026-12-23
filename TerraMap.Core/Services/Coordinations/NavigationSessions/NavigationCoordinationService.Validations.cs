// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.Places;
using TerraMap.Core.Models.Services.Coordinations.NavigationSessions.Exceptions;

namespace TerraMap.Core.Services.Coordinations.NavigationSessions
{
    internal partial class NavigationCoordinationService
    {
        private static void ValidateNavigationRequestIsNotNull(NavigationRequest navigationRequest)
        {
            if (navigationRequest is null)
            {
                throw new NullNavigationCoordinationException(message: "Navigation request is null.");
            }
        }

        private static void ValidatePlaceExists(List<Place> places)
        {
            if (places.Count is 0)
            {
                throw new NotFoundNavigationCoordinationException(
                    message: "Could not find a place to navigate to.");
            }
        }
    }
}
