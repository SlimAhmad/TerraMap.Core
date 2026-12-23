// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using TerraMap.Navigation.Models.Services.Orchestrations.TripPlannings.Exceptions;
using TerraMap.Navigation.Models.Services.Processings.Routes.Exceptions;
using TerraMap.Navigation.Models.Services.Processings.Trips.Exceptions;
using Xeptions;

namespace TerraMap.Navigation.Services.Orchestrations.TripPlannings
{
    internal partial class TripPlanningOrchestrationService
    {
        private delegate ValueTask<T> ReturningFunction<T>();

        private async ValueTask<T> TryCatch<T>(ReturningFunction<T> returningFunction)
        {
            try
            {
                return await returningFunction();
            }
            catch (RouteProcessingDependencyValidationException routeProcessingDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    routeProcessingDependencyValidationException.InnerException as Xeption);
            }
            catch (TripProcessingValidationException tripProcessingValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    tripProcessingValidationException.InnerException as Xeption);
            }
            catch (TripProcessingDependencyValidationException tripProcessingDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    tripProcessingDependencyValidationException.InnerException as Xeption);
            }
        }

        private async ValueTask<TripPlanningOrchestrationDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var tripPlanningOrchestrationDependencyValidationException =
                new TripPlanningOrchestrationDependencyValidationException(
                    message: "Trip planning orchestration dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(tripPlanningOrchestrationDependencyValidationException);

            return tripPlanningOrchestrationDependencyValidationException;
        }
    }
}
