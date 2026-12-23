// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace TerraMap.Core.Models.Services.Orchestrations.FleetPlans.Exceptions
{
    public class FailedFleetPlanOrchestrationServiceException : Xeption
    {
        public FailedFleetPlanOrchestrationServiceException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
