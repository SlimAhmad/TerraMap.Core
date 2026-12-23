// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmRoutes.Exceptions;
using Xeptions;

namespace TerraMap.Providers.Osrm.Services.Foundations.OsrmRoutes
{
    internal partial class OsrmRouteService
    {
        private delegate ValueTask<List<Route>> ReturningRoutesFunction();

        private async ValueTask<List<Route>> TryCatch(
            ReturningRoutesFunction returningRoutesFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningRoutesFunction();
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested is false)
            {
                var timeoutException =
                    new TimeoutException("The dependency operation timed out.");

                var timeoutOsrmRouteException =
                    new TimeoutOsrmRouteException(
                        message: "Failed OSRM route timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutOsrmRouteException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullOsrmRouteRequestException nullOsrmRouteRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullOsrmRouteRequestException);
            }
            catch (InvalidOsrmRouteRequestException invalidOsrmRouteRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidOsrmRouteRequestException);
            }
            catch (RejectedOsrmRouteException rejectedOsrmRouteException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(rejectedOsrmRouteException);
            }
            catch (HttpRequestException httpRequestException)
                when (httpRequestException.StatusCode is null
                    or HttpStatusCode.Unauthorized
                    or HttpStatusCode.Forbidden
                    or HttpStatusCode.NotFound)
            {
                var failedOsrmRouteDependencyException =
                    new FailedOsrmRouteDependencyException(
                        message: "Failed OSRM route dependency error occurred, contact support.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogCriticalDependencyExceptionAsync(
                    failedOsrmRouteDependencyException);
            }
            catch (HttpRequestException httpRequestException)
            {
                var failedOsrmRouteDependencyException =
                    new FailedOsrmRouteDependencyException(
                        message: "Failed OSRM route dependency error occurred, contact support.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedOsrmRouteDependencyException);
            }
            catch (JsonException jsonException)
            {
                var failedOsrmRouteDependencyException =
                    new FailedOsrmRouteDependencyException(
                        message: "Failed OSRM route dependency error occurred, contact support.",
                        innerException: jsonException,
                        data: jsonException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedOsrmRouteDependencyException);
            }
            catch (Exception exception)
            {
                var failedOsrmRouteServiceException =
                    new FailedOsrmRouteServiceException(
                        message: "Failed OSRM route service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedOsrmRouteServiceException);
            }
        }

        private async ValueTask<OsrmRouteValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var osrmRouteValidationException =
                new OsrmRouteValidationException(
                    message: "OSRM route validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(osrmRouteValidationException);

            return osrmRouteValidationException;
        }

        private async ValueTask<OsrmRouteDependencyValidationException> CreateAndLogDependencyValidationExceptionAsync(
            Xeption exception)
        {
            var osrmRouteDependencyValidationException =
                new OsrmRouteDependencyValidationException(
                    message: "OSRM route dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(osrmRouteDependencyValidationException);

            return osrmRouteDependencyValidationException;
        }

        private async ValueTask<OsrmRouteDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
            Xeption exception)
        {
            var osrmRouteDependencyException =
                new OsrmRouteDependencyException(
                    message: "OSRM route dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogCriticalAsync(osrmRouteDependencyException);

            return osrmRouteDependencyException;
        }

        private async ValueTask<OsrmRouteDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var osrmRouteDependencyException =
                new OsrmRouteDependencyException(
                    message: "OSRM route dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(osrmRouteDependencyException);

            return osrmRouteDependencyException;
        }

        private async ValueTask<OsrmRouteServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var osrmRouteServiceException =
                new OsrmRouteServiceException(
                    message: "OSRM route service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(osrmRouteServiceException);

            return osrmRouteServiceException;
        }
    }
}
