// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Providers.LocationFeed.Models.Brokers.VehicleLocationFeeds;

namespace TerraMap.Providers.LocationFeed.Brokers.VehicleLocationFeeds
{
    // Each state is complete and never changes, so many drivers and many maps can use the feed at
    // once without a lock. Each one knows the state after it, so a caller that waits can't miss it.
    internal sealed class VehicleLocationFeedBroker : IVehicleLocationFeedBroker
    {
        private VehicleLocationState state = new VehicleLocationState();

        public async ValueTask<VehicleLocationState> SelectStateAsync(
            CancellationToken cancellationToken = default)
        {
            return Volatile.Read(ref this.state);
        }

        public async ValueTask<VehicleLocationState> SelectNextStateAsync(
            VehicleLocationState vehicleLocationState,
            CancellationToken cancellationToken = default)
        {
            return await vehicleLocationState.NextStateSource.Task.WaitAsync(cancellationToken);
        }

        // Updates nothing if another caller changed the state in the meantime.
        public async ValueTask<bool> TryUpdateStateAsync(
            VehicleLocationState newState,
            VehicleLocationState currentState,
            CancellationToken cancellationToken = default)
        {
            VehicleLocationState foundState =
                Interlocked.CompareExchange(ref this.state, value: newState, comparand: currentState);

            return ReferenceEquals(foundState, currentState)
                && currentState.NextStateSource.TrySetResult(newState);
        }
    }
}
