// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Abstractions.Routes
{
    /// <summary>
    /// Defines the limits of roads that a route provider can respect.
    /// </summary>
    public enum RouteVehicleLimit
    {
        /// <summary>
        /// The height that a road allows.
        /// </summary>
        Height,

        /// <summary>
        /// The width that a road allows.
        /// </summary>
        Width,

        /// <summary>
        /// The length that a road allows.
        /// </summary>
        Length,

        /// <summary>
        /// The weight that a road allows.
        /// </summary>
        Weight,

        /// <summary>
        /// The weight on one axle that a road allows.
        /// </summary>
        AxleLoad,

        /// <summary>
        /// Whether a road allows hazardous goods.
        /// </summary>
        HazardousGoods
    }
}
