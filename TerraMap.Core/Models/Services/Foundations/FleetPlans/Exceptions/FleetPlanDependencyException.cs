// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.FleetPlans.Exceptions
{
    internal class FleetPlanDependencyException : Xeption
    {
        public FleetPlanDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
