// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using TerraMap.Abstractions.Routes;

namespace TerraMap.Abstractions.OptimizedRoutes
{
    /// <summary>
    /// Represents a fast order to visit stops in, and the route that does it.
    /// </summary>
    public class OptimizedRoute
    {
        /// <summary>
        /// Gets or sets the positions of the stops in the request, counted from zero, in the order to
        /// visit them. Each stop is there once, also when the route goes back to the first one.
        /// </summary>
        public List<int> StopIndexes { get; set; }

        /// <summary>
        /// Gets or sets the route through the stops in that order, with a leg for each way between two
        /// stops. A round trip has one more leg, back to the first stop.
        /// </summary>
        public Route Route { get; set; }
    }
}
