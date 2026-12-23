// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using TerraMap.Abstractions.Routes;

namespace TerraMap.Abstractions.MatchedRoutes
{
    /// <summary>
    /// Represents a recorded trace to match to roads.
    /// </summary>
    public class MatchedRouteRequest
    {
        /// <summary>
        /// Gets or sets the recorded points, in order. A trace needs at least two.
        /// </summary>
        public List<TracePoint> Points { get; set; }

        /// <summary>
        /// Gets or sets how to travel.
        /// </summary>
        public RouteProfile Profile { get; set; }
    }
}
