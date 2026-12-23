// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using TerraMap.Abstractions.FleetPlans;
using TerraMap.Providers.Vroom.Models.Services.Foundations.VroomFleetPlans.Exceptions;
using Xeptions;

namespace TerraMap.Providers.Vroom.Services.Foundations.VroomFleetPlans
{
    internal partial class VroomFleetPlanService
    {
        private delegate ValueTask<FleetPlan> ReturningFleetPlanFunction();

        private async ValueTask<FleetPlan> TryCatch(
            ReturningFleetPlanFunction returningFleetPlanFunction)
        {
            try
            {
                return await returningFleetPlanFunction();
            }
            catch (NullVroomFleetPlanRequestException nullVroomFleetPlanRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullVroomFleetPlanRequestException);
            }
            catch (InvalidVroomFleetPlanRequestException invalidVroomFleetPlanRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidVroomFleetPlanRequestException);
            }
        }

        private async ValueTask<VroomFleetPlanValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var vroomFleetPlanValidationException =
                new VroomFleetPlanValidationException(
                    message: "VROOM fleet plan validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(vroomFleetPlanValidationException);

            return vroomFleetPlanValidationException;
        }
    }
}
