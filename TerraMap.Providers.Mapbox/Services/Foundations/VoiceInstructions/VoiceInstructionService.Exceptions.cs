// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.VoiceInstructions.Exceptions;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.VoiceInstructions.Exceptions;
using Xeptions;

namespace TerraMap.Providers.Mapbox.Services.Foundations.VoiceInstructions
{
    internal partial class VoiceInstructionService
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

                var timeoutVoiceInstructionException =
                    new TimeoutVoiceInstructionException(
                        message: "Failed voice instruction timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutVoiceInstructionException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullVoiceInstructionException nullVoiceInstructionException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullVoiceInstructionException);
            }
            catch (InvalidVoiceInstructionException invalidVoiceInstructionException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidVoiceInstructionException);
            }
            catch (Exception exception)
                when (exception is IVoiceProviderValidationException)
            {
                var rejectedVoiceInstructionException =
                    new RejectedVoiceInstructionException(
                        message: "Voice instruction was rejected by the provider, fix the errors and try again.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(rejectedVoiceInstructionException);
            }
            catch (Exception exception)
                when (exception is IVoiceProviderDependencyException or IVoiceProviderServiceException)
            {
                var failedVoiceInstructionDependencyException =
                    new FailedVoiceInstructionDependencyException(
                        message: "Failed voice instruction dependency error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogDependencyExceptionAsync(failedVoiceInstructionDependencyException);
            }
            catch (Exception exception)
            {
                var failedVoiceInstructionServiceException =
                    new FailedVoiceInstructionServiceException(
                        message: "Failed voice instruction service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedVoiceInstructionServiceException);
            }
        }

        private async ValueTask<VoiceInstructionValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var voiceInstructionValidationException =
                new VoiceInstructionValidationException(
                    message: "Voice instruction validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(voiceInstructionValidationException);

            return voiceInstructionValidationException;
        }

        private async ValueTask<VoiceInstructionDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var voiceInstructionDependencyValidationException =
                new VoiceInstructionDependencyValidationException(
                    message: "Voice instruction dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(voiceInstructionDependencyValidationException);

            return voiceInstructionDependencyValidationException;
        }

        private async ValueTask<VoiceInstructionDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var voiceInstructionDependencyException =
                new VoiceInstructionDependencyException(
                    message: "Voice instruction dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(voiceInstructionDependencyException);

            return voiceInstructionDependencyException;
        }

        private async ValueTask<VoiceInstructionServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var voiceInstructionServiceException =
                new VoiceInstructionServiceException(
                    message: "Voice instruction service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(voiceInstructionServiceException);

            return voiceInstructionServiceException;
        }
    }
}
