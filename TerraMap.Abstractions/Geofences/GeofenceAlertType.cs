// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Abstractions.Geofences
{
    /// <summary>
    /// Defines what a vehicle did to cause an alert.
    /// </summary>
    public enum GeofenceAlertType
    {
        /// <summary>
        /// The vehicle entered the geofence, or was in it when it was seen first.
        /// </summary>
        Entered,

        /// <summary>
        /// The vehicle left the geofence.
        /// </summary>
        Left
    }
}
