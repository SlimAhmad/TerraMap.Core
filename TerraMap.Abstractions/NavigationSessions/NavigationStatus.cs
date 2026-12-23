// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Abstractions.NavigationSessions
{
    /// <summary>
    /// Lists the states of a trip.
    /// </summary>
    public enum NavigationStatus
    {
        /// <summary>
        /// The traveller follows the route.
        /// </summary>
        OnRoute,

        /// <summary>
        /// The traveller left the route, and there is no new route yet.
        /// </summary>
        OffRoute,

        /// <summary>
        /// The traveller left the route and has a new one from where they are.
        /// </summary>
        Rerouted,

        /// <summary>
        /// The traveller reached the last waypoint.
        /// </summary>
        Arrived
    }
}
