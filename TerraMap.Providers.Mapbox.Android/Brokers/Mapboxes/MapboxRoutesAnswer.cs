// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using Com.Mapbox.Navigation.Base.Route;

namespace TerraMap.Providers.Mapbox.Android.Brokers.Mapboxes
{
    internal sealed class MapboxRoutesAnswer
    {
        internal string Code { get; init; }
        internal string Message { get; init; }
        internal IList<NavigationRoute> NavigationRoutes { get; init; }
    }
}
