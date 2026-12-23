// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.NavigationSessions;

namespace TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes
{
    internal class MapboxTrip
    {
        public Guid Id { get; set; }
        public NavigationRequest Request { get; set; }
        public string Coordinates { get; set; }
        public DateTimeOffset StartedDate { get; set; }
        public MapboxRouteResponse RouteResponse { get; set; }
    }
}
