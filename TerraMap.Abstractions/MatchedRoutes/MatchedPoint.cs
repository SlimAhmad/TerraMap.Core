// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Geometries;

namespace TerraMap.Abstractions.MatchedRoutes
{
    /// <summary>
    /// Represents a recorded point on the road that it was matched to.
    /// </summary>
    public class MatchedPoint
    {
        /// <summary>
        /// Gets or sets the position of the point in the trace, counted from zero.
        /// </summary>
        public int TraceIndex { get; set; }

        /// <summary>
        /// Gets or sets where the point is on the road.
        /// </summary>
        public Coordinate Coordinate { get; set; }

        /// <summary>
        /// Gets or sets the name of the road, or null if it has none.
        /// </summary>
        public string RoadName { get; set; }
    }
}
