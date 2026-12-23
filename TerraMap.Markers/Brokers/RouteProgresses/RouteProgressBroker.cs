// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;
using TerraMap.Markers.Models.Services.Foundations.RouteProgresses;

namespace TerraMap.Markers.Brokers.RouteProgresses
{
    internal class RouteProgressBroker : IRouteProgressBroker
    {
        private readonly ConcurrentDictionary<string, RouteProgress> routeProgresses =
            new ConcurrentDictionary<string, RouteProgress>();

        public async ValueTask InsertOrUpdateRouteProgressAsync(RouteProgress routeProgress) =>
            this.routeProgresses[routeProgress.Route.MarkerId] = routeProgress;

        public async ValueTask<RouteProgress> SelectRouteProgressByMarkerIdAsync(string markerId) =>
            this.routeProgresses.GetValueOrDefault(markerId);

        public async ValueTask DeleteRouteProgressByMarkerIdAsync(string markerId) =>
            this.routeProgresses.TryRemove(markerId, out _);
    }
}
