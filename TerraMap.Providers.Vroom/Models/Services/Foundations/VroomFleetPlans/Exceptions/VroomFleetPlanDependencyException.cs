// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Vroom.Models.Services.Foundations.VroomFleetPlans.Exceptions
{
    internal class VroomFleetPlanDependencyException : Xeption
    {
        public VroomFleetPlanDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
