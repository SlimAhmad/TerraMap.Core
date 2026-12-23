// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Locations;
using TerraMap.Core.Models.Services.Foundations.Locations.Exceptions;

namespace TerraMap.Core.Services.Foundations.Locations
{
    internal partial class LocationService
    {
        private static void ValidateLocationRequestOnRetrieve(LocationRequest locationRequest)
        {
            ValidateLocationRequestIsNotNull(locationRequest);
        }

        private static void ValidateLocationRequestIsNotNull(LocationRequest locationRequest)
        {
            if (locationRequest is null)
            {
                throw new NullLocationRequestException(message: "Location request is null.");
            }
        }
    }
}
