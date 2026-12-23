// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.VehicleLocations;
using TerraMap.Providers.LocationFeed.Models.Services.Foundations.VehicleLocationFeeds.Exceptions;

namespace TerraMap.Providers.LocationFeed.Services.Foundations.VehicleLocationFeeds
{
    internal partial class VehicleLocationFeedService
    {
        private static void ValidateVehicleLocationsAreNotNull(List<VehicleLocation> vehicleLocations)
        {
            if (vehicleLocations is null)
            {
                throw new NullVehicleLocationFeedException(message: "Vehicle locations are null.");
            }
        }
    }
}
