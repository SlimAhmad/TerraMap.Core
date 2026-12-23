// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Providers.LocationFeed.Models.Brokers.VehicleLocationFeeds;

namespace TerraMap.Providers.LocationFeed.Brokers.VehicleLocationFeeds
{
    internal interface IVehicleLocationFeedBroker
    {
        ValueTask<VehicleLocationState> SelectStateAsync(CancellationToken cancellationToken = default);

        ValueTask<VehicleLocationState> SelectNextStateAsync(
            VehicleLocationState vehicleLocationState,
            CancellationToken cancellationToken = default);

        ValueTask<bool> TryUpdateStateAsync(
            VehicleLocationState newState,
            VehicleLocationState currentState,
            CancellationToken cancellationToken = default);
    }
}
