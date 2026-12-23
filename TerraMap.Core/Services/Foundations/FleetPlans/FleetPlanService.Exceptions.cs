// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.FleetPlans;
using TerraMap.Abstractions.FleetPlans.Exceptions;
using TerraMap.Core.Models.Services.Foundations.FleetPlans.Exceptions;
using Xeptions;

namespace TerraMap.Core.Services.Foundations.FleetPlans
{
    internal partial class FleetPlanService
    {
        private delegate ValueTask<FleetPlan> ReturningFleetPlanFunction();

        private async ValueTask<FleetPlan> TryCatch(
            ReturningFleetPlanFunction returningFleetPlanFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningFleetPlanFunction();
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested is false)
            {
                var timeoutException =
                    new TimeoutException("The dependency operation timed out.");

                var timeoutFleetPlanException =
                    new TimeoutFleetPlanException(
                        message: "Failed fleet plan timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutFleetPlanException);
            }
            catch (OperationCanceledException)
            {
                throw;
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
            catch (Exception exception)
                when (exception is IFleetPlanProviderValidationException)
            {
                var rejectedFleetPlanException =
                    new RejectedFleetPlanException(
                        message: "Fleet plan request was rejected by the provider, fix the errors and try again.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(rejectedFleetPlanException);
            }
            catch (Exception exception)
                when (exception is IFleetPlanProviderDependencyException or IFleetPlanProviderServiceException)
            {
                var failedFleetPlanDependencyException =
                    new FailedFleetPlanDependencyException(
                        message: "Failed fleet plan dependency error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogDependencyExceptionAsync(failedFleetPlanDependencyException);
            }
            catch (Exception exception)
            {
                var failedFleetPlanServiceException =
                    new FailedFleetPlanServiceException(
                        message: "Failed fleet plan service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedFleetPlanServiceException);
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

        private async ValueTask<FleetPlanDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var fleetPlanDependencyValidationException =
                new FleetPlanDependencyValidationException(
                    message: "Fleet plan dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(fleetPlanDependencyValidationException);

            return fleetPlanDependencyValidationException;
        }

        private async ValueTask<FleetPlanDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var fleetPlanDependencyException =
                new FleetPlanDependencyException(
                    message: "Fleet plan dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(fleetPlanDependencyException);

            return fleetPlanDependencyException;
        }

        private async ValueTask<FleetPlanServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var fleetPlanServiceException =
                new FleetPlanServiceException(
                    message: "Fleet plan service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(fleetPlanServiceException);

            return fleetPlanServiceException;
        }
    }
}
