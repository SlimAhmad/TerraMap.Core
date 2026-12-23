// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.FleetPlans;
using TerraMap.Providers.Vroom.Models.Services.Foundations.VroomFleetPlans.Exceptions;

namespace TerraMap.Providers.Vroom.Services.Foundations.VroomFleetPlans
{
    internal partial class VroomFleetPlanService
    {
        private static void ValidateFleetPlanRequestIsNotNull(FleetPlanRequest fleetPlanRequest)
        {
            if (fleetPlanRequest is null)
            {
                throw new NullVroomFleetPlanRequestException(
                    message: "VROOM fleet plan request is null.");
            }
        }

        private static void ValidateFleetPlanRequestOnRetrieve(FleetPlanRequest fleetPlanRequest)
        {
            ValidateFleetPlanRequestIsNotNull(fleetPlanRequest);
        }
    }
}
