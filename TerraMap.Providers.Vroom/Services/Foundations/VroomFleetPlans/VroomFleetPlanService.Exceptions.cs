// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.FleetPlans;
using TerraMap.Providers.Vroom.Models.Services.Foundations.VroomFleetPlans.Exceptions;
using Xeptions;

namespace TerraMap.Providers.Vroom.Services.Foundations.VroomFleetPlans
{
    internal partial class VroomFleetPlanService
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

                var timeoutVroomFleetPlanException =
                    new TimeoutVroomFleetPlanException(
                        message: "Failed VROOM fleet plan timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutVroomFleetPlanException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullVroomFleetPlanRequestException nullVroomFleetPlanRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullVroomFleetPlanRequestException);
            }
            catch (InvalidVroomFleetPlanRequestException invalidVroomFleetPlanRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidVroomFleetPlanRequestException);
            }
            catch (RejectedVroomFleetPlanException rejectedVroomFleetPlanException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(rejectedVroomFleetPlanException);
            }
            catch (HttpRequestException httpRequestException)
                when (httpRequestException.StatusCode is null
                    or HttpStatusCode.Unauthorized
                    or HttpStatusCode.Forbidden
                    or HttpStatusCode.NotFound)
            {
                var failedVroomFleetPlanDependencyException =
                    new FailedVroomFleetPlanDependencyException(
                        message: "Failed VROOM fleet plan dependency error occurred, contact support.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogCriticalDependencyExceptionAsync(
                    failedVroomFleetPlanDependencyException);
            }
            catch (HttpRequestException httpRequestException)
            {
                var failedVroomFleetPlanDependencyException =
                    new FailedVroomFleetPlanDependencyException(
                        message: "Failed VROOM fleet plan dependency error occurred, contact support.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedVroomFleetPlanDependencyException);
            }
            catch (JsonException jsonException)
            {
                var failedVroomFleetPlanDependencyException =
                    new FailedVroomFleetPlanDependencyException(
                        message: "Failed VROOM fleet plan dependency error occurred, contact support.",
                        innerException: jsonException,
                        data: jsonException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedVroomFleetPlanDependencyException);
            }
            catch (Exception exception)
            {
                var failedVroomFleetPlanServiceException =
                    new FailedVroomFleetPlanServiceException(
                        message: "Failed VROOM fleet plan service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedVroomFleetPlanServiceException);
            }
        }

        private async ValueTask<VroomFleetPlanValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var vroomFleetPlanValidationException =
                new VroomFleetPlanValidationException(
                    message: "VROOM fleet plan validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(vroomFleetPlanValidationException);

            return vroomFleetPlanValidationException;
        }

        private async ValueTask<VroomFleetPlanDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var vroomFleetPlanDependencyValidationException =
                new VroomFleetPlanDependencyValidationException(
                    message: "VROOM fleet plan dependency validation error occurred, " +
                        "fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(vroomFleetPlanDependencyValidationException);

            return vroomFleetPlanDependencyValidationException;
        }

        private async ValueTask<VroomFleetPlanDependencyException>
            CreateAndLogCriticalDependencyExceptionAsync(Xeption exception)
        {
            var vroomFleetPlanDependencyException =
                new VroomFleetPlanDependencyException(
                    message: "VROOM fleet plan dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogCriticalAsync(vroomFleetPlanDependencyException);

            return vroomFleetPlanDependencyException;
        }

        private async ValueTask<VroomFleetPlanDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var vroomFleetPlanDependencyException =
                new VroomFleetPlanDependencyException(
                    message: "VROOM fleet plan dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(vroomFleetPlanDependencyException);

            return vroomFleetPlanDependencyException;
        }

        private async ValueTask<VroomFleetPlanServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var vroomFleetPlanServiceException =
                new VroomFleetPlanServiceException(
                    message: "VROOM fleet plan service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(vroomFleetPlanServiceException);

            return vroomFleetPlanServiceException;
        }
    }
}
