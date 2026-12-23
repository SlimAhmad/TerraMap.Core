// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace TerraMap.Markers.Models.Services.Orchestrations.Markers.Exceptions
{
    internal class FailedMarkerOrchestrationServiceException : Xeption
    {
        public FailedMarkerOrchestrationServiceException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
