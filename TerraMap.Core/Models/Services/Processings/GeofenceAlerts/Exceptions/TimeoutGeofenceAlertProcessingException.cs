// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace TerraMap.Core.Models.Services.Processings.GeofenceAlerts.Exceptions
{
    internal class TimeoutGeofenceAlertProcessingException : Xeption
    {
        public TimeoutGeofenceAlertProcessingException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
