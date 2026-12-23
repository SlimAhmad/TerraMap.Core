// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using TerraMap.Abstractions.FleetPlans;
using TerraMap.Providers.Vroom.Models.Brokers.Vrooms;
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

            Validate(
                (Rule: IsInvalid(fleetPlanRequest.Vehicles), Parameter: nameof(FleetPlanRequest.Vehicles)),
                (Rule: IsInvalid(fleetPlanRequest.Jobs), Parameter: nameof(FleetPlanRequest.Jobs)));
        }

        private static void ValidateVroomPlanResponse(VroomPlanResponse vroomPlanResponse)
        {
            if (vroomPlanResponse.Code is InputErrorCode or TooLargeErrorCode)
            {
                throw new RejectedVroomFleetPlanException(
                    message: $"VROOM fleet plan request was rejected by the server: {vroomPlanResponse.Error}");
            }

            if (vroomPlanResponse.Code is not SuccessCode)
            {
                throw new UnplannedVroomFleetPlanException(
                    message: $"VROOM fleet plan could not be made by the server: {vroomPlanResponse.Error}");
            }
        }

        private static dynamic IsInvalid<T>(List<T> items) where T : class => new
        {
            Condition = items is not { Count: > 0 } || items.Contains(null),
            Message = "At least 1 is required"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidVroomFleetPlanRequestException =
                new InvalidVroomFleetPlanRequestException(
                    message: "VROOM fleet plan request is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidVroomFleetPlanRequestException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidVroomFleetPlanRequestException.ThrowIfContainsErrors();
        }
    }
}
