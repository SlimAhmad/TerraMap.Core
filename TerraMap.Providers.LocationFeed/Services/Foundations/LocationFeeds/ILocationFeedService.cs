// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;
using TerraMap.Providers.LocationFeed.Models.Brokers.LocationFeeds;

namespace TerraMap.Providers.LocationFeed.Services.Foundations.LocationFeeds
{
    internal interface ILocationFeedService
    {
        ValueTask<Location> AddLocationAsync(
            Location location,
            CancellationToken cancellationToken = default);

        ValueTask<Location> RetrieveLocationAsync(
            LocationRequest locationRequest,
            CancellationToken cancellationToken = default);
    }
}
