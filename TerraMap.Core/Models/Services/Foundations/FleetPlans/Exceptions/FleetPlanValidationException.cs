// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.FleetPlans.Exceptions
{
    internal class FleetPlanValidationException : Xeption
    {
        public FleetPlanValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
