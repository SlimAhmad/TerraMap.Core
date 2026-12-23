// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Routes;

namespace TerraMap.Abstractions.RouteMatrices
{
    /// <summary>
    /// Represents what to ask a route matrix provider for.
    /// </summary>
    public class RouteMatrixRequest
    {
        /// <summary>
        /// Gets or sets where travellers start.
        /// </summary>
        public List<Coordinate> Origins { get; set; }

        /// <summary>
        /// Gets or sets where travellers go.
        /// </summary>
        public List<Coordinate> Destinations { get; set; }

        /// <summary>
        /// Gets or sets how to travel.
        /// </summary>
        public RouteProfile Profile { get; set; }

        /// <summary>
        /// Gets or sets the size and the load of the vehicle, or null to ignore the limits of roads.
        /// </summary>
        public RouteVehicle Vehicle { get; set; }
    }
}
