// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Vroom.Models.Services.Foundations.VroomFleetPlans.Exceptions
{
    public class NullVroomFleetPlanRequestException : Xeption
    {
        public NullVroomFleetPlanRequestException(string message)
            : base(message)
        { }
    }
}
