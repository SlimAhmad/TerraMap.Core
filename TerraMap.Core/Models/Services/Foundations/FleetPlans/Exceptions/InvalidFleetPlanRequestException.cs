// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.FleetPlans.Exceptions
{
    public class InvalidFleetPlanRequestException : Xeption
    {
        public InvalidFleetPlanRequestException(string message)
            : base(message)
        { }
    }
}
