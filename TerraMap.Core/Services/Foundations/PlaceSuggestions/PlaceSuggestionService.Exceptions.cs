// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.PlaceSuggestions;
using TerraMap.Abstractions.PlaceSuggestions.Exceptions;
using TerraMap.Core.Models.Services.Foundations.PlaceSuggestions.Exceptions;
using Xeptions;

namespace TerraMap.Core.Services.Foundations.PlaceSuggestions
{
    internal partial class PlaceSuggestionService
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

                var timeoutPlaceSuggestionException =
                    new TimeoutPlaceSuggestionException(
                        message: "Failed place suggestion timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutPlaceSuggestionException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullPlaceSuggestionRequestException nullPlaceSuggestionRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullPlaceSuggestionRequestException);
            }
            catch (InvalidPlaceSuggestionRequestException invalidPlaceSuggestionRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidPlaceSuggestionRequestException);
            }
            catch (NullPlaceSuggestionException nullPlaceSuggestionException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullPlaceSuggestionException);
            }
            catch (InvalidPlaceSuggestionException invalidPlaceSuggestionException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidPlaceSuggestionException);
            }
            catch (NotSupportedPlaceSuggestionException notSupportedPlaceSuggestionException)
            {
                throw await CreateAndLogValidationExceptionAsync(notSupportedPlaceSuggestionException);
            }
            catch (Exception exception)
                when (exception is IPlaceSuggestionProviderValidationException)
            {
                var rejectedPlaceSuggestionException =
                    new RejectedPlaceSuggestionException(
                        message: "Place suggestion request was rejected by the provider, fix the errors and try again.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(rejectedPlaceSuggestionException);
            }
            catch (Exception exception)
                when (exception is IPlaceSuggestionProviderDependencyException
                    or IPlaceSuggestionProviderServiceException)
            {
                var failedPlaceSuggestionDependencyException =
                    new FailedPlaceSuggestionDependencyException(
                        message: "Failed place suggestion dependency error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogDependencyExceptionAsync(failedPlaceSuggestionDependencyException);
            }
            catch (Exception exception)
            {
                var failedPlaceSuggestionServiceException =
                    new FailedPlaceSuggestionServiceException(
                        message: "Failed place suggestion service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedPlaceSuggestionServiceException);
            }
        }

        private async ValueTask<PlaceSuggestionValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var placeSuggestionValidationException =
                new PlaceSuggestionValidationException(
                    message: "Place suggestion validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(placeSuggestionValidationException);

            return placeSuggestionValidationException;
        }

        private async ValueTask<PlaceSuggestionDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var placeSuggestionDependencyValidationException =
                new PlaceSuggestionDependencyValidationException(
                    message: "Place suggestion dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(placeSuggestionDependencyValidationException);

            return placeSuggestionDependencyValidationException;
        }

        private async ValueTask<PlaceSuggestionDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var placeSuggestionDependencyException =
                new PlaceSuggestionDependencyException(
                    message: "Place suggestion dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(placeSuggestionDependencyException);

            return placeSuggestionDependencyException;
        }

        private async ValueTask<PlaceSuggestionServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var placeSuggestionServiceException =
                new PlaceSuggestionServiceException(
                    message: "Place suggestion service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(placeSuggestionServiceException);

            return placeSuggestionServiceException;
        }
    }
}
