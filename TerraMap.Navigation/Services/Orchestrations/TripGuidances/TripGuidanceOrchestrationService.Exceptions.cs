// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using TerraMap.Navigation.Models.Services.Orchestrations.TripGuidances.Exceptions;
using TerraMap.Navigation.Models.Services.Processings.Locations.Exceptions;
using TerraMap.Navigation.Models.Services.Processings.Trips.Exceptions;
using TerraMap.Navigation.Models.Services.Processings.VoiceInstructions.Exceptions;
using Xeptions;

namespace TerraMap.Navigation.Services.Orchestrations.TripGuidances
{
    internal partial class TripGuidanceOrchestrationService
    {
        private delegate ValueTask<T> ReturningFunction<T>();

        private async ValueTask<T> TryCatch<T>(ReturningFunction<T> returningFunction)
        {
            try
            {
                return await returningFunction();
            }
            catch (LocationProcessingDependencyValidationException locationProcessingDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    locationProcessingDependencyValidationException.InnerException as Xeption);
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
            catch (VoiceInstructionProcessingDependencyValidationException
                voiceInstructionProcessingDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    voiceInstructionProcessingDependencyValidationException.InnerException as Xeption);
            }
        }

        private async ValueTask<TripGuidanceOrchestrationDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var tripGuidanceOrchestrationDependencyValidationException =
                new TripGuidanceOrchestrationDependencyValidationException(
                    message: "Trip guidance orchestration dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(tripGuidanceOrchestrationDependencyValidationException);

            return tripGuidanceOrchestrationDependencyValidationException;
        }
    }
}
