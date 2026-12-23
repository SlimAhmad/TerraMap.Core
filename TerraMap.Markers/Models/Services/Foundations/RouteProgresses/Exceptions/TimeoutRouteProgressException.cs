// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace TerraMap.Markers.Models.Services.Foundations.RouteProgresses.Exceptions
{
    internal class TimeoutRouteProgressException : Xeption
    {
        public TimeoutRouteProgressException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
