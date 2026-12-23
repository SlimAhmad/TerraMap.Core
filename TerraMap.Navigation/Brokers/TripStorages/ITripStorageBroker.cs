// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Navigation.Models.Services.Foundations.Trips;

namespace TerraMap.Navigation.Brokers.TripStorages
{
    internal interface ITripStorageBroker
    {
        ValueTask<Trip> InsertTripAsync(Trip trip, CancellationToken cancellationToken = default);
    }
}
