// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Locations;

namespace TerraMap.Abstractions.Geofences
{
    /// <summary>
    /// Tells that a vehicle entered or left a geofence.
    /// </summary>
    public class GeofenceAlert
    {
        /// <summary>
        /// Gets or sets what the vehicle did.
        /// </summary>
        public GeofenceAlertType Type { get; set; }

        /// <summary>
        /// Gets or sets what the app knows the vehicle by.
        /// </summary>
        public string VehicleId { get; set; }

        /// <summary>
        /// Gets or sets the geofence that the vehicle entered or left.
        /// </summary>
        public Geofence Geofence { get; set; }

        /// <summary>
        /// Gets or sets the location that caused the alert. The vehicle crossed the edge before it.
        /// </summary>
        public Location Location { get; set; }
    }
}
