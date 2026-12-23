// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.VehicleLocations;
using TerraMap.Core.Models.Services.Foundations.VehicleLocations.Exceptions;

namespace TerraMap.Core.Services.Foundations.VehicleLocations
{
    internal partial class VehicleLocationService
    {
        private static void ValidateVehicleLocationRequestIsNotNull(VehicleLocationRequest vehicleLocationRequest)
        {
            if (vehicleLocationRequest is null)
            {
                throw new NullVehicleLocationRequestException(message: "Vehicle location request is null.");
            }
        }
    }
}
