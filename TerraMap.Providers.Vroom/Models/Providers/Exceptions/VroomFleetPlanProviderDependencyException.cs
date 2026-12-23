// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections;
using TerraMap.Abstractions.FleetPlans.Exceptions;
using Xeptions;

namespace TerraMap.Providers.Vroom.Models.Providers.Exceptions
{
    public class VroomFleetPlanProviderDependencyException : Xeption, IFleetPlanProviderDependencyException
    {
        public VroomFleetPlanProviderDependencyException(
            string message,
            Xeption innerException,
            IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
