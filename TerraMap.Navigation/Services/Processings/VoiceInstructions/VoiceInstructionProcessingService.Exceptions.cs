// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Navigation.Models.Services.Foundations.VoiceInstructions.Exceptions;
using TerraMap.Navigation.Models.Services.Processings.VoiceInstructions.Exceptions;
using Xeptions;

namespace TerraMap.Navigation.Services.Processings.VoiceInstructions
{
    internal partial class VoiceInstructionProcessingService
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

                var timeoutVoiceInstructionProcessingException =
                    new TimeoutVoiceInstructionProcessingException(
                        message: "Failed voice instruction processing timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutVoiceInstructionProcessingException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (VoiceInstructionValidationException voiceInstructionValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    voiceInstructionValidationException.InnerException as Xeption);
            }
            catch (VoiceInstructionDependencyValidationException voiceInstructionDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    voiceInstructionDependencyValidationException.InnerException as Xeption);
            }
            catch (VoiceInstructionDependencyException voiceInstructionDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    voiceInstructionDependencyException.InnerException as Xeption);
            }
            catch (VoiceInstructionServiceException voiceInstructionServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    voiceInstructionServiceException.InnerException as Xeption);
            }
            catch (Exception exception)
            {
                var failedVoiceInstructionProcessingServiceException =
                    new FailedVoiceInstructionProcessingServiceException(
                        message: "Failed voice instruction processing service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedVoiceInstructionProcessingServiceException);
            }
        }

        private async ValueTask<VoiceInstructionProcessingDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var voiceInstructionProcessingDependencyValidationException =
                new VoiceInstructionProcessingDependencyValidationException(
                    message: "Voice instruction processing dependency validation error occurred, fix the " +
                        "errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(voiceInstructionProcessingDependencyValidationException);

            return voiceInstructionProcessingDependencyValidationException;
        }

        private async ValueTask<VoiceInstructionProcessingDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var voiceInstructionProcessingDependencyException =
                new VoiceInstructionProcessingDependencyException(
                    message: "Voice instruction processing dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(voiceInstructionProcessingDependencyException);

            return voiceInstructionProcessingDependencyException;
        }

        private async ValueTask<VoiceInstructionProcessingServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var voiceInstructionProcessingServiceException =
                new VoiceInstructionProcessingServiceException(
                    message: "Voice instruction processing service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(voiceInstructionProcessingServiceException);

            return voiceInstructionProcessingServiceException;
        }
    }
}
