// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Abstractions.Routes
{
    /// <summary>
    /// Lists what a traveller does at the start of a step.
    /// </summary>
    public enum RouteManeuverType
    {
        /// <summary>
        /// Keep going on the same way.
        /// </summary>
        Continue,

        /// <summary>
        /// Start the route.
        /// </summary>
        Depart,

        /// <summary>
        /// Reach a waypoint or the end of the route.
        /// </summary>
        Arrive,

        /// <summary>
        /// Turn onto another way.
        /// </summary>
        Turn,

        /// <summary>
        /// Merge onto a way.
        /// </summary>
        Merge,

        /// <summary>
        /// Take a side of a fork.
        /// </summary>
        Fork,

        /// <summary>
        /// Take a ramp onto a highway.
        /// </summary>
        EnterRamp,

        /// <summary>
        /// Take a ramp off a highway.
        /// </summary>
        ExitRamp,

        /// <summary>
        /// Enter a roundabout and leave it at an exit.
        /// </summary>
        Roundabout,

        /// <summary>
        /// Leave a roundabout.
        /// </summary>
        ExitRoundabout
    }
}
