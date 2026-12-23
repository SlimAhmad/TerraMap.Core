// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Geometries;

namespace TerraMap.Samples.Blazor.Models.Rides
{
    /// <summary>
    /// Represents where the car is, as the phone of the driver sends it.
    /// </summary>
    public class RidePosition
    {
        public RideStage Stage { get; set; }
        public Coordinate Coordinate { get; set; }
    }
}
