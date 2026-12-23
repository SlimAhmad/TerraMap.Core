// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Processings.Geofences.Exceptions
{
    public class InvalidGeofenceException : Xeption
    {
        public InvalidGeofenceException(string message)
            : base(message)
        { }
    }
}
