// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.RouteMatrices;

namespace TerraMap.Abstractions.FleetPlans
{
    /// <summary>
    /// Represents what to ask a fleet plan provider for.
    /// </summary>
    public class FleetPlanRequest
    {
        /// <summary>
        /// Gets or sets the vehicles that can do the jobs. At least one is needed.
        /// </summary>
        public List<FleetVehicle> Vehicles { get; set; }

        /// <summary>
        /// Gets or sets the jobs to share out. At least one is needed.
        /// </summary>
        public List<FleetJob> Jobs { get; set; }

        /// <summary>
        /// Gets or sets every place of the vehicles and the jobs, for <see cref="RouteMatrices"/>. TerraMap
        /// sets it if a vehicle has a <see cref="FleetVehicle.RouteVehicle"/>, so apps don't need to.
        /// </summary>
        public List<Coordinate> Locations { get; set; }

        /// <summary>
        /// Gets or sets the travel times that the provider must use for vehicles with a
        /// <see cref="FleetVehicle.RouteMatrixIndex"/>. The origins and the destinations of each matrix are
        /// <see cref="Locations"/>. TerraMap sets it, so apps don't need to.
        /// </summary>
        public List<RouteMatrix> RouteMatrices { get; set; }
    }
}
