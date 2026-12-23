// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace TerraMap.Providers.Mapbox.Models.Services.Orchestrations.MapboxTrips.Exceptions
{
    public class FailedMapboxTripOrchestrationServiceException : Xeption
    {
        public FailedMapboxTripOrchestrationServiceException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
