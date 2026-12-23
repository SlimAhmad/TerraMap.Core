// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Locations;

namespace TerraMap.Navigation.Services.Foundations.Locations
{
    internal interface ILocationService
    {
        ValueTask<Location> RetrieveLocationAsync(
            LocationRequest locationRequest,
            CancellationToken cancellationToken = default);
    }
}
