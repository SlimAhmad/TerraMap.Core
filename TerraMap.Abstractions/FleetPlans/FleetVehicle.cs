// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Routes;

namespace TerraMap.Abstractions.FleetPlans
{
    /// <summary>
    /// Represents a vehicle, and its driver, that can do jobs.
    /// </summary>
    public class FleetVehicle
    {
        /// <summary>
        /// Gets or sets the name of the vehicle in the plan. It must be different from the other vehicles.
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets where the vehicle starts, or null to start at its first job. A vehicle needs a start
        /// or an end.
        /// </summary>
        public Coordinate Start { get; set; }

        /// <summary>
        /// Gets or sets where the vehicle ends, or null to end at its last job.
        /// </summary>
        public Coordinate End { get; set; }

        /// <summary>
        /// Gets or sets how the vehicle travels.
        /// </summary>
        public RouteProfile Profile { get; set; }

        /// <summary>
        /// Gets or sets the size and the load of the vehicle, so that its route avoids roads that don't allow
        /// it, or null for no limits. If a vehicle of the plan has it, the travel times and the lines of all
        /// routes come from the route matrix provider and the route provider of the app.
        /// </summary>
        public RouteVehicle RouteVehicle { get; set; }

        /// <summary>
        /// Gets or sets the position of the vehicle's travel times in <see cref="FleetPlanRequest.RouteMatrices"/>,
        /// counted from zero, or null if the provider finds them. TerraMap sets it, so apps don't need to.
        /// </summary>
        public int? RouteMatrixIndex { get; set; }

        /// <summary>
        /// Gets or sets when the vehicle can work, travel included. It's required, because arrival times
        /// follow from it.
        /// </summary>
        public TimeWindow WorkingHours { get; set; }

        /// <summary>
        /// Gets or sets the rests that the driver must take in the working hours, or null for none. The plan
        /// has them only for vehicles that have jobs.
        /// </summary>
        public List<FleetBreak> Breaks { get; set; }

        /// <summary>
        /// Gets or sets how much the vehicle can carry in each measure that the app chooses, for example
        /// kilograms and boxes. Null means that loads don't matter.
        /// </summary>
        public List<int> Capacities { get; set; }

        /// <summary>
        /// Gets or sets what the vehicle or its driver can do, for example "cold", or null for nothing special.
        /// </summary>
        public List<string> Skills { get; set; }

        /// <summary>
        /// Gets or sets how many stops for jobs the vehicle may make, or null for no limit.
        /// </summary>
        public int? MaximumStopCount { get; set; }
    }
}
