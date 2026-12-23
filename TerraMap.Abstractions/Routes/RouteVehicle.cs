// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Abstractions.Routes
{
    /// <summary>
    /// Represents the size and the load of the vehicle that a route is for, so that the route avoids roads
    /// that don't allow it.
    /// </summary>
    /// <remarks>
    /// The route is only as good as the map data. Signs along the road always count more.
    /// </remarks>
    public class RouteVehicle
    {
        /// <summary>
        /// Gets or sets the height in meters, with the load, or null if it isn't known.
        /// </summary>
        public double? HeightInMeters { get; set; }

        /// <summary>
        /// Gets or sets the width in meters, or null if it isn't known.
        /// </summary>
        public double? WidthInMeters { get; set; }

        /// <summary>
        /// Gets or sets the length in meters, with a trailer, or null if it isn't known.
        /// </summary>
        public double? LengthInMeters { get; set; }

        /// <summary>
        /// Gets or sets the weight in metric tonnes, with the load, or null if it isn't known.
        /// </summary>
        public double? WeightInTonnes { get; set; }

        /// <summary>
        /// Gets or sets the weight on the heaviest axle in metric tonnes, or null if it isn't known.
        /// </summary>
        public double? AxleLoadInTonnes { get; set; }

        /// <summary>
        /// Gets or sets whether the load is dangerous, so that some roads and tunnels are forbidden.
        /// </summary>
        public bool IsCarryingHazardousGoods { get; set; }
    }
}
