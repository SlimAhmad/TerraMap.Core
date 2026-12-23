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
using TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmRouteMatrices.Exceptions;
using Xeptions;

namespace TerraMap.Providers.Osrm.Services.Foundations.OsrmRouteMatrices
{
    internal partial class OsrmRouteMatrixService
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

                var timeoutOsrmRouteMatrixException =
                    new TimeoutOsrmRouteMatrixException(
                        message: "Failed OSRM route matrix timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutOsrmRouteMatrixException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullOsrmRouteMatrixRequestException nullOsrmRouteMatrixRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullOsrmRouteMatrixRequestException);
            }
            catch (InvalidOsrmRouteMatrixRequestException invalidOsrmRouteMatrixRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidOsrmRouteMatrixRequestException);
            }
            catch (RejectedOsrmRouteMatrixException rejectedOsrmRouteMatrixException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(rejectedOsrmRouteMatrixException);
            }
            catch (HttpRequestException httpRequestException)
                when (httpRequestException.StatusCode is null
                    or HttpStatusCode.Unauthorized
                    or HttpStatusCode.Forbidden
                    or HttpStatusCode.NotFound)
            {
                var failedOsrmRouteMatrixDependencyException =
                    new FailedOsrmRouteMatrixDependencyException(
                        message: "Failed OSRM route matrix dependency error occurred, contact support.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogCriticalDependencyExceptionAsync(
                    failedOsrmRouteMatrixDependencyException);
            }
            catch (HttpRequestException httpRequestException)
            {
                var failedOsrmRouteMatrixDependencyException =
                    new FailedOsrmRouteMatrixDependencyException(
                        message: "Failed OSRM route matrix dependency error occurred, contact support.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedOsrmRouteMatrixDependencyException);
            }
            catch (JsonException jsonException)
            {
                var failedOsrmRouteMatrixDependencyException =
                    new FailedOsrmRouteMatrixDependencyException(
                        message: "Failed OSRM route matrix dependency error occurred, contact support.",
                        innerException: jsonException,
                        data: jsonException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedOsrmRouteMatrixDependencyException);
            }
            catch (Exception exception)
            {
                var failedOsrmRouteMatrixServiceException =
                    new FailedOsrmRouteMatrixServiceException(
                        message: "Failed OSRM route matrix service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedOsrmRouteMatrixServiceException);
            }
        }

        private async ValueTask<OsrmRouteMatrixValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var osrmRouteMatrixValidationException =
                new OsrmRouteMatrixValidationException(
                    message: "OSRM route matrix validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(osrmRouteMatrixValidationException);

            return osrmRouteMatrixValidationException;
        }

        private async ValueTask<OsrmRouteMatrixDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var osrmRouteMatrixDependencyValidationException =
                new OsrmRouteMatrixDependencyValidationException(
                    message: "OSRM route matrix dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(osrmRouteMatrixDependencyValidationException);

            return osrmRouteMatrixDependencyValidationException;
        }

        private async ValueTask<OsrmRouteMatrixDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
            Xeption exception)
        {
            var osrmRouteMatrixDependencyException =
                new OsrmRouteMatrixDependencyException(
                    message: "OSRM route matrix dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogCriticalAsync(osrmRouteMatrixDependencyException);

            return osrmRouteMatrixDependencyException;
        }

        private async ValueTask<OsrmRouteMatrixDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var osrmRouteMatrixDependencyException =
                new OsrmRouteMatrixDependencyException(
                    message: "OSRM route matrix dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(osrmRouteMatrixDependencyException);

            return osrmRouteMatrixDependencyException;
        }

        private async ValueTask<OsrmRouteMatrixServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var osrmRouteMatrixServiceException =
                new OsrmRouteMatrixServiceException(
                    message: "OSRM route matrix service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(osrmRouteMatrixServiceException);

            return osrmRouteMatrixServiceException;
        }
    }
}
