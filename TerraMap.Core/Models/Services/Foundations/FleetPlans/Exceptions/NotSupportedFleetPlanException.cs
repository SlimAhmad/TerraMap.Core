// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.FleetPlans.Exceptions
{
    public class NotSupportedFleetPlanException : Xeption
    {
        public NotSupportedFleetPlanException(string message)
            : base(message)
        { }
    }
}
