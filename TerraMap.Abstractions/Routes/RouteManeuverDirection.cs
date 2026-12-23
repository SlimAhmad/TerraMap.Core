// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Abstractions.Routes
{
    /// <summary>
    /// Lists the directions of a maneuver.
    /// </summary>
    public enum RouteManeuverDirection
    {
        /// <summary>
        /// The maneuver has no direction.
        /// </summary>
        None,

        /// <summary>
        /// Straight on.
        /// </summary>
        Straight,

        /// <summary>
        /// A slight right.
        /// </summary>
        SlightRight,

        /// <summary>
        /// A right.
        /// </summary>
        Right,

        /// <summary>
        /// A sharp right.
        /// </summary>
        SharpRight,

        /// <summary>
        /// Back the way the traveller came.
        /// </summary>
        UTurn,

        /// <summary>
        /// A sharp left.
        /// </summary>
        SharpLeft,

        /// <summary>
        /// A left.
        /// </summary>
        Left,

        /// <summary>
        /// A slight left.
        /// </summary>
        SlightLeft
    }
}
