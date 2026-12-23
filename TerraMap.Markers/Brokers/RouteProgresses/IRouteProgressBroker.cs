// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System.Threading.Tasks;
using TerraMap.Markers.Models.Services.Foundations.RouteProgresses;

namespace TerraMap.Markers.Brokers.RouteProgresses
{
    internal interface IRouteProgressBroker
    {
        ValueTask InsertOrUpdateRouteProgressAsync(RouteProgress routeProgress);
        ValueTask<RouteProgress> SelectRouteProgressByMarkerIdAsync(string markerId);
        ValueTask DeleteRouteProgressByMarkerIdAsync(string markerId);
    }
}
