// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace TerraMap.Navigation.Models.Services.Orchestrations.TripGuidances.Exceptions
{
    public class TimeoutTripGuidanceOrchestrationException : Xeption
    {
        public TimeoutTripGuidanceOrchestrationException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
