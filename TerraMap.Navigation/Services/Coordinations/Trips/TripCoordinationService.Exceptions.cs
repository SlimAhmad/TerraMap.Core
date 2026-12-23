// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using TerraMap.Navigation.Models.Services.Coordinations.Trips.Exceptions;
using TerraMap.Navigation.Models.Services.Orchestrations.TripGuidances.Exceptions;
using TerraMap.Navigation.Models.Services.Orchestrations.TripPlannings.Exceptions;
using Xeptions;

namespace TerraMap.Navigation.Services.Coordinations.Trips
{
    internal partial class TripCoordinationService
    {
        private delegate ValueTask<T> ReturningFunction<T>();

        private async ValueTask<T> TryCatch<T>(ReturningFunction<T> returningFunction)
        {
            try
            {
                return await returningFunction();
            }
            catch (TripGuidanceOrchestrationDependencyValidationException
                tripGuidanceOrchestrationDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    tripGuidanceOrchestrationDependencyValidationException.InnerException as Xeption);
            }
            catch (TripPlanningOrchestrationDependencyValidationException
                tripPlanningOrchestrationDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    tripPlanningOrchestrationDependencyValidationException.InnerException as Xeption);
            }
        }

        private async ValueTask<TripCoordinationDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var tripCoordinationDependencyValidationException =
                new TripCoordinationDependencyValidationException(
                    message: "Trip coordination dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(tripCoordinationDependencyValidationException);

            return tripCoordinationDependencyValidationException;
        }
    }
}
