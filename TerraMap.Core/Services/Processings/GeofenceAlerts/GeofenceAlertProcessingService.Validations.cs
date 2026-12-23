// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Geofences;
using TerraMap.Core.Models.Services.Processings.GeofenceAlerts.Exceptions;

namespace TerraMap.Core.Services.Processings.GeofenceAlerts
{
    internal partial class GeofenceAlertProcessingService
    {
        private static void ValidateGeofenceAlertRequest(GeofenceAlertRequest geofenceAlertRequest)
        {
            ValidateGeofenceAlertRequestIsNotNull(geofenceAlertRequest);
        }

        private static void ValidateGeofenceAlertRequestIsNotNull(GeofenceAlertRequest geofenceAlertRequest)
        {
            if (geofenceAlertRequest is null)
            {
                throw new NullGeofenceAlertRequestException(message: "Geofence alert request is null.");
            }
        }
    }
}
