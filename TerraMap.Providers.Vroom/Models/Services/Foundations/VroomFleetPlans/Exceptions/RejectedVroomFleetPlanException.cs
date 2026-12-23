// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Vroom.Models.Services.Foundations.VroomFleetPlans.Exceptions
{
    public class RejectedVroomFleetPlanException : Xeption
    {
        public RejectedVroomFleetPlanException(string message)
            : base(message)
        { }
    }
}
