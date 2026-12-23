// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.FleetPlans;
using TerraMap.Core.Models.Services.Foundations.FleetPlans.Exceptions;

namespace TerraMap.Core.Services.Foundations.FleetPlans
{
    internal partial class FleetPlanService
    {
        private static void ValidateFleetPlanRequestOnRetrieve(FleetPlanRequest fleetPlanRequest)
        {
            ValidateFleetPlanRequestIsNotNull(fleetPlanRequest);
        }

        private static void ValidateFleetPlanRequestIsNotNull(FleetPlanRequest fleetPlanRequest)
        {
            if (fleetPlanRequest is null)
            {
                throw new NullFleetPlanRequestException(message: "Fleet plan request is null.");
            }
        }
    }
}
