// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using TerraMap.Abstractions.FleetPlans;
using TerraMap.Core.Models.Services.Foundations.FleetPlans.Exceptions;
using Xeptions;

namespace TerraMap.Core.Services.Foundations.FleetPlans
{
    internal partial class FleetPlanService
    {
        private delegate ValueTask<FleetPlan> ReturningFleetPlanFunction();

        private async ValueTask<FleetPlan> TryCatch(
            ReturningFleetPlanFunction returningFleetPlanFunction)
        {
            try
            {
                return await returningFleetPlanFunction();
            }
            catch (NullFleetPlanRequestException nullFleetPlanRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullFleetPlanRequestException);
            }
            catch (InvalidFleetPlanRequestException invalidFleetPlanRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidFleetPlanRequestException);
            }
            catch (NotSupportedFleetPlanException notSupportedFleetPlanException)
            {
                throw await CreateAndLogValidationExceptionAsync(notSupportedFleetPlanException);
            }
        }

        private async ValueTask<FleetPlanValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var fleetPlanValidationException =
                new FleetPlanValidationException(
                    message: "Fleet plan validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(fleetPlanValidationException);

            return fleetPlanValidationException;
        }
    }
}
