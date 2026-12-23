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
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Providers.Valhalla.Models.Services.Foundations.ValhallaRouteMatrices.Exceptions;
using Xeptions;

namespace TerraMap.Providers.Valhalla.Services.Foundations.ValhallaRouteMatrices
{
    internal partial class ValhallaRouteMatrixService
    {
        private delegate ValueTask<RouteMatrix> ReturningRouteMatrixFunction();

        private async ValueTask<RouteMatrix> TryCatch(
            ReturningRouteMatrixFunction returningRouteMatrixFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningRouteMatrixFunction();
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested is false)
            {
                var timeoutException =
                    new TimeoutException("The dependency operation timed out.");

                var timeoutValhallaRouteMatrixException =
                    new TimeoutValhallaRouteMatrixException(
                        message: "Failed Valhalla route matrix timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutValhallaRouteMatrixException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullValhallaRouteMatrixRequestException nullValhallaRouteMatrixRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullValhallaRouteMatrixRequestException);
            }
            catch (InvalidValhallaRouteMatrixRequestException invalidValhallaRouteMatrixRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidValhallaRouteMatrixRequestException);
            }
            catch (RejectedValhallaRouteMatrixException rejectedValhallaRouteMatrixException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(rejectedValhallaRouteMatrixException);
            }
            catch (HttpRequestException httpRequestException)
                when (httpRequestException.StatusCode is null
                    or HttpStatusCode.Unauthorized
                    or HttpStatusCode.Forbidden
                    or HttpStatusCode.NotFound)
            {
                var failedValhallaRouteMatrixDependencyException =
                    new FailedValhallaRouteMatrixDependencyException(
                        message: "Failed Valhalla route matrix dependency error occurred, contact support.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogCriticalDependencyExceptionAsync(
                    failedValhallaRouteMatrixDependencyException);
            }
            catch (HttpRequestException httpRequestException)
            {
                var failedValhallaRouteMatrixDependencyException =
                    new FailedValhallaRouteMatrixDependencyException(
                        message: "Failed Valhalla route matrix dependency error occurred, contact support.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedValhallaRouteMatrixDependencyException);
            }
            catch (JsonException jsonException)
            {
                var failedValhallaRouteMatrixDependencyException =
                    new FailedValhallaRouteMatrixDependencyException(
                        message: "Failed Valhalla route matrix dependency error occurred, contact support.",
                        innerException: jsonException,
                        data: jsonException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedValhallaRouteMatrixDependencyException);
            }
            catch (Exception exception)
            {
                var failedValhallaRouteMatrixServiceException =
                    new FailedValhallaRouteMatrixServiceException(
                        message: "Failed Valhalla route matrix service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedValhallaRouteMatrixServiceException);
            }
        }

        private async ValueTask<ValhallaRouteMatrixValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var valhallaRouteMatrixValidationException =
                new ValhallaRouteMatrixValidationException(
                    message: "Valhalla route matrix validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(valhallaRouteMatrixValidationException);

            return valhallaRouteMatrixValidationException;
        }

        private async ValueTask<ValhallaRouteMatrixDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var valhallaRouteMatrixDependencyValidationException =
                new ValhallaRouteMatrixDependencyValidationException(
                    message: "Valhalla route matrix dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(valhallaRouteMatrixDependencyValidationException);

            return valhallaRouteMatrixDependencyValidationException;
        }

        private async ValueTask<ValhallaRouteMatrixDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
            Xeption exception)
        {
            var valhallaRouteMatrixDependencyException =
                new ValhallaRouteMatrixDependencyException(
                    message: "Valhalla route matrix dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogCriticalAsync(valhallaRouteMatrixDependencyException);

            return valhallaRouteMatrixDependencyException;
        }

        private async ValueTask<ValhallaRouteMatrixDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var valhallaRouteMatrixDependencyException =
                new ValhallaRouteMatrixDependencyException(
                    message: "Valhalla route matrix dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(valhallaRouteMatrixDependencyException);

            return valhallaRouteMatrixDependencyException;
        }

        private async ValueTask<ValhallaRouteMatrixServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var valhallaRouteMatrixServiceException =
                new ValhallaRouteMatrixServiceException(
                    message: "Valhalla route matrix service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(valhallaRouteMatrixServiceException);

            return valhallaRouteMatrixServiceException;
        }
    }
}
