// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.FleetPlans.Exceptions
{
    public class NullFleetPlanRequestException : Xeption
    {
        public NullFleetPlanRequestException(string message)
            : base(message)
        { }
    }
}
