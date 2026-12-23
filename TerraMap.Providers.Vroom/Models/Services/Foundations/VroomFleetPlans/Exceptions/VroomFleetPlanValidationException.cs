// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Vroom.Models.Services.Foundations.VroomFleetPlans.Exceptions
{
    internal class VroomFleetPlanValidationException : Xeption
    {
        public VroomFleetPlanValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
