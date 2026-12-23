// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace TerraMap.Navigation.Models.Services.Orchestrations.TripPlannings.Exceptions
{
    public class FailedTripPlanningOrchestrationServiceException : Xeption
    {
        public FailedTripPlanningOrchestrationServiceException(
            string message,
            Exception innerException,
            IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
