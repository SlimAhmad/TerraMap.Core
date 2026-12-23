// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.VehicleLocations;

namespace TerraMap.Providers.LocationFeed.Services.Foundations.VehicleLocationFeeds
{
    internal interface IVehicleLocationFeedService
    {
        ValueTask<List<VehicleLocation>> AddVehicleLocationsAsync(
            List<VehicleLocation> vehicleLocations,
            CancellationToken cancellationToken = default);

        ValueTask<VehicleLocation> RemoveVehicleLocationByIdAsync(
            string vehicleId,
            CancellationToken cancellationToken = default);

        ValueTask<VehicleLocationUpdate> RetrieveVehicleLocationsAsync(
            VehicleLocationRequest vehicleLocationRequest,
            CancellationToken cancellationToken = default);
    }
}
