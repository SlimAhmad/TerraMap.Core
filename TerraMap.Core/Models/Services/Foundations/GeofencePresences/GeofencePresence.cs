// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;

namespace TerraMap.Core.Models.Services.Foundations.GeofencePresences
{
    /// <summary>
    /// Represents the geofences that a vehicle was in at its last known location. It never changes. A
    /// new location replaces it.
    /// </summary>
    internal class GeofencePresence
    {
        public string VehicleId { get; init; }
        public DateTimeOffset RecordedAt { get; init; }
        public List<string> GeofenceIds { get; init; }
    }
}
