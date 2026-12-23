// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace TerraMap.Markers.Models.Services.Orchestrations.Routes.Exceptions
{
    internal class FailedRouteOrchestrationServiceException : Xeption
    {
        public FailedRouteOrchestrationServiceException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
