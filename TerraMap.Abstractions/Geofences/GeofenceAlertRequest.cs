// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using TerraMap.Abstractions.VehicleLocations;

namespace TerraMap.Abstractions.Geofences
{
    /// <summary>
    /// Represents a request for the alerts that new locations of vehicles cause.
    /// </summary>
    public class GeofenceAlertRequest
    {
        /// <summary>
        /// Gets or sets all geofences to watch. Each one needs its own id. A vehicle causes no alert
        /// for a geofence that is no longer in the list.
        /// </summary>
        public List<Geofence> Geofences { get; set; }

        /// <summary>
        /// Gets or sets the new locations of the vehicles. A location that isn't newer than the last
        /// one of the same vehicle is ignored.
        /// </summary>
        public List<VehicleLocation> VehicleLocations { get; set; }

        /// <summary>
        /// Gets or sets how far outside a geofence a vehicle must be before it counts as having left,
        /// in meters. It keeps a vehicle that is parked at the edge from causing an alert each time that
        /// its measured location jumps. The default is 20.
        /// </summary>
        public double LeaveMarginInMeters { get; set; } = 20;
    }
}
