// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Orchestrations.FleetPlans.Exceptions
{
    internal class FleetPlanOrchestrationDependencyException : Xeption
    {
        public FleetPlanOrchestrationDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
