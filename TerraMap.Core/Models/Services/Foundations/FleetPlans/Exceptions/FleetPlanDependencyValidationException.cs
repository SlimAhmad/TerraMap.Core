// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.FleetPlans.Exceptions
{
    internal class FleetPlanDependencyValidationException : Xeption
    {
        public FleetPlanDependencyValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
