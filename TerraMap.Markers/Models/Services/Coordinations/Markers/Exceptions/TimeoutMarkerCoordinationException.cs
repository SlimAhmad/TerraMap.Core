// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace TerraMap.Markers.Models.Services.Coordinations.Markers.Exceptions
{
    internal class TimeoutMarkerCoordinationException : Xeption
    {
        public TimeoutMarkerCoordinationException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
