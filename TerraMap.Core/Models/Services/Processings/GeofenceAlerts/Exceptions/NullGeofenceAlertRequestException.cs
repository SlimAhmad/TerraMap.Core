// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Processings.GeofenceAlerts.Exceptions
{
    internal class NullGeofenceAlertRequestException : Xeption
    {
        public NullGeofenceAlertRequestException(string message)
            : base(message)
        { }
    }
}
