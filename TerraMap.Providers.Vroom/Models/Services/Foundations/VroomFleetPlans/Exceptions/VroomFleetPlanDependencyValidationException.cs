// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Vroom.Models.Services.Foundations.VroomFleetPlans.Exceptions
{
    internal class VroomFleetPlanDependencyValidationException : Xeption
    {
        public VroomFleetPlanDependencyValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
