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
using TerraMap.Abstractions.MatchedRoutes;
using TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmMatchedRoutes.Exceptions;
using Xeptions;

namespace TerraMap.Providers.Osrm.Services.Foundations.OsrmMatchedRoutes
{
    internal partial class OsrmMatchedRouteService
    {
        private delegate ValueTask<List<MatchedRoute>> ReturningMatchedRoutesFunction();

        private async ValueTask<List<MatchedRoute>> TryCatch(
            ReturningMatchedRoutesFunction returningMatchedRoutesFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningMatchedRoutesFunction();
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested is false)
            {
                var timeoutException =
                    new TimeoutException("The dependency operation timed out.");

                var timeoutOsrmMatchedRouteException =
                    new TimeoutOsrmMatchedRouteException(
                        message: "Failed OSRM matched route timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutOsrmMatchedRouteException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullOsrmMatchedRouteRequestException nullOsrmMatchedRouteRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullOsrmMatchedRouteRequestException);
            }
            catch (InvalidOsrmMatchedRouteRequestException invalidOsrmMatchedRouteRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidOsrmMatchedRouteRequestException);
            }
            catch (RejectedOsrmMatchedRouteException rejectedOsrmMatchedRouteException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(rejectedOsrmMatchedRouteException);
            }
            catch (HttpRequestException httpRequestException)
                when (httpRequestException.StatusCode is null
                    or HttpStatusCode.Unauthorized
                    or HttpStatusCode.Forbidden
                    or HttpStatusCode.NotFound)
            {
                var failedOsrmMatchedRouteDependencyException =
                    new FailedOsrmMatchedRouteDependencyException(
                        message: "Failed OSRM matched route dependency error occurred, contact support.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogCriticalDependencyExceptionAsync(
                    failedOsrmMatchedRouteDependencyException);
            }
            catch (HttpRequestException httpRequestException)
            {
                var failedOsrmMatchedRouteDependencyException =
                    new FailedOsrmMatchedRouteDependencyException(
                        message: "Failed OSRM matched route dependency error occurred, contact support.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedOsrmMatchedRouteDependencyException);
            }
            catch (JsonException jsonException)
            {
                var failedOsrmMatchedRouteDependencyException =
                    new FailedOsrmMatchedRouteDependencyException(
                        message: "Failed OSRM matched route dependency error occurred, contact support.",
                        innerException: jsonException,
                        data: jsonException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedOsrmMatchedRouteDependencyException);
            }
            catch (Exception exception)
            {
                var failedOsrmMatchedRouteServiceException =
                    new FailedOsrmMatchedRouteServiceException(
                        message: "Failed OSRM matched route service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedOsrmMatchedRouteServiceException);
            }
        }

        private async ValueTask<OsrmMatchedRouteValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var osrmMatchedRouteValidationException =
                new OsrmMatchedRouteValidationException(
                    message: "OSRM matched route validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(osrmMatchedRouteValidationException);

            return osrmMatchedRouteValidationException;
        }

        private async ValueTask<OsrmMatchedRouteDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var osrmMatchedRouteDependencyValidationException =
                new OsrmMatchedRouteDependencyValidationException(
                    message: "OSRM matched route dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(osrmMatchedRouteDependencyValidationException);

            return osrmMatchedRouteDependencyValidationException;
        }

        private async ValueTask<OsrmMatchedRouteDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
            Xeption exception)
        {
            var osrmMatchedRouteDependencyException =
                new OsrmMatchedRouteDependencyException(
                    message: "OSRM matched route dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogCriticalAsync(osrmMatchedRouteDependencyException);

            return osrmMatchedRouteDependencyException;
        }

        private async ValueTask<OsrmMatchedRouteDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var osrmMatchedRouteDependencyException =
                new OsrmMatchedRouteDependencyException(
                    message: "OSRM matched route dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(osrmMatchedRouteDependencyException);

            return osrmMatchedRouteDependencyException;
        }

        private async ValueTask<OsrmMatchedRouteServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var osrmMatchedRouteServiceException =
                new OsrmMatchedRouteServiceException(
                    message: "OSRM matched route service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(osrmMatchedRouteServiceException);

            return osrmMatchedRouteServiceException;
        }
    }
}
