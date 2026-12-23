// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Core.Models.Services.Foundations.Addresses.Exceptions;
using TerraMap.Core.Models.Services.Foundations.Places.Exceptions;
using TerraMap.Core.Models.Services.Foundations.PlaceSuggestions.Exceptions;
using TerraMap.Core.Models.Services.Orchestrations.Places.Exceptions;
using Xeptions;

namespace TerraMap.Core.Services.Orchestrations.Places
{
    internal partial class PlaceOrchestrationService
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

                var timeoutPlaceOrchestrationException =
                    new TimeoutPlaceOrchestrationException(
                        message: "Failed place orchestration timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutPlaceOrchestrationException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (AddressValidationException addressValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    addressValidationException.InnerException as Xeption);
            }
            catch (AddressDependencyValidationException addressDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    addressDependencyValidationException.InnerException as Xeption);
            }
            catch (PlaceValidationException placeValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    placeValidationException.InnerException as Xeption);
            }
            catch (PlaceDependencyValidationException placeDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    placeDependencyValidationException.InnerException as Xeption);
            }
            catch (PlaceSuggestionValidationException placeSuggestionValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    placeSuggestionValidationException.InnerException as Xeption);
            }
            catch (PlaceSuggestionDependencyValidationException placeSuggestionDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    placeSuggestionDependencyValidationException.InnerException as Xeption);
            }
            catch (AddressDependencyException addressDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    addressDependencyException.InnerException as Xeption);
            }
            catch (AddressServiceException addressServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    addressServiceException.InnerException as Xeption);
            }
            catch (PlaceDependencyException placeDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    placeDependencyException.InnerException as Xeption);
            }
            catch (PlaceServiceException placeServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    placeServiceException.InnerException as Xeption);
            }
            catch (PlaceSuggestionDependencyException placeSuggestionDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    placeSuggestionDependencyException.InnerException as Xeption);
            }
            catch (PlaceSuggestionServiceException placeSuggestionServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    placeSuggestionServiceException.InnerException as Xeption);
            }
            catch (Exception exception)
            {
                var failedPlaceOrchestrationServiceException =
                    new FailedPlaceOrchestrationServiceException(
                        message: "Failed place orchestration service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedPlaceOrchestrationServiceException);
            }
        }

        private async ValueTask<PlaceOrchestrationDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var placeOrchestrationDependencyValidationException =
                new PlaceOrchestrationDependencyValidationException(
                    message: "Place orchestration dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(placeOrchestrationDependencyValidationException);

            return placeOrchestrationDependencyValidationException;
        }

        private async ValueTask<PlaceOrchestrationDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var placeOrchestrationDependencyException =
                new PlaceOrchestrationDependencyException(
                    message: "Place orchestration dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(placeOrchestrationDependencyException);

            return placeOrchestrationDependencyException;
        }

        private async ValueTask<PlaceOrchestrationServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var placeOrchestrationServiceException =
                new PlaceOrchestrationServiceException(
                    message: "Place orchestration service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(placeOrchestrationServiceException);

            return placeOrchestrationServiceException;
        }
    }
}
