// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace TerraMap.Markers.Models.Services.Foundations.MarkerMovements.Exceptions
{
    internal class TimeoutMarkerMovementException : Xeption
    {
        public TimeoutMarkerMovementException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
