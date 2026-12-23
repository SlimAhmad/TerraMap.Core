// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Routes;

namespace TerraMap.Abstractions.OptimizedRoutes
{
    /// <summary>
    /// Represents what to ask an optimized route provider for.
    /// </summary>
    public class OptimizedRouteRequest
    {
        /// <summary>
        /// Gets or sets the coordinates to visit, in any order. The route always starts at the first one.
        /// At least two are needed.
        /// </summary>
        public List<Coordinate> Stops { get; set; }

        /// <summary>
        /// Gets or sets how to travel.
        /// </summary>
        public RouteProfile Profile { get; set; }

        /// <summary>
        /// Gets or sets whether the route goes back to the first stop. If it doesn't, the route ends at
        /// the last stop.
        /// </summary>
        public bool IsRoundTrip { get; set; }

        /// <summary>
        /// Gets or sets the language of the instructions, for example "en", or null for the
        /// provider's default.
        /// </summary>
        public string Language { get; set; }
    }
}
