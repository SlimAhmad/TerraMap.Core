// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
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

        private async ValueTask<T> TryCatch<T>(
            ReturningFunction<T> returningFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningFunction();
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested is false)
            {
                var timeoutException =
                    new TimeoutException("The dependency operation timed out.");

                var timeoutTripGuidanceOrchestrationException =
                    new TimeoutTripGuidanceOrchestrationException(
                        message: "Failed trip guidance orchestration timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutTripGuidanceOrchestrationException);
            }
            catch (OperationCanceledException)
            {
                throw;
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
            catch (LocationProcessingDependencyException locationProcessingDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    locationProcessingDependencyException.InnerException as Xeption);
            }
            catch (LocationProcessingServiceException locationProcessingServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    locationProcessingServiceException.InnerException as Xeption);
            }
            catch (TripProcessingDependencyException tripProcessingDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    tripProcessingDependencyException.InnerException as Xeption);
            }
            catch (TripProcessingServiceException tripProcessingServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    tripProcessingServiceException.InnerException as Xeption);
            }
            catch (VoiceInstructionProcessingDependencyException voiceInstructionProcessingDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    voiceInstructionProcessingDependencyException.InnerException as Xeption);
            }
            catch (VoiceInstructionProcessingServiceException voiceInstructionProcessingServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    voiceInstructionProcessingServiceException.InnerException as Xeption);
            }
            catch (Exception exception)
            {
                var failedTripGuidanceOrchestrationServiceException =
                    new FailedTripGuidanceOrchestrationServiceException(
                        message: "Failed trip guidance orchestration service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedTripGuidanceOrchestrationServiceException);
            }
        }

        private async ValueTask<TripGuidanceOrchestrationDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var tripGuidanceOrchestrationDependencyValidationException =
                new TripGuidanceOrchestrationDependencyValidationException(
                    message: "Trip guidance orchestration dependency validation error occurred, fix the " +
                        "errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(tripGuidanceOrchestrationDependencyValidationException);

            return tripGuidanceOrchestrationDependencyValidationException;
        }

        private async ValueTask<TripGuidanceOrchestrationDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var tripGuidanceOrchestrationDependencyException =
                new TripGuidanceOrchestrationDependencyException(
                    message: "Trip guidance orchestration dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(tripGuidanceOrchestrationDependencyException);

            return tripGuidanceOrchestrationDependencyException;
        }

        private async ValueTask<TripGuidanceOrchestrationServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var tripGuidanceOrchestrationServiceException =
                new TripGuidanceOrchestrationServiceException(
                    message: "Trip guidance orchestration service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(tripGuidanceOrchestrationServiceException);

            return tripGuidanceOrchestrationServiceException;
        }
    }
}
