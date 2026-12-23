// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Processings.GeofenceAlerts.Exceptions
{
    internal class GeofenceAlertProcessingValidationException : Xeption
    {
        public GeofenceAlertProcessingValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
