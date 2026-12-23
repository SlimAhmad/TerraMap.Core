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
using TerraMap.Abstractions.OptimizedRoutes;
using TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmOptimizedRoutes.Exceptions;
using Xeptions;

namespace TerraMap.Providers.Osrm.Services.Foundations.OsrmOptimizedRoutes
{
    internal partial class OsrmOptimizedRouteService
    {
        private delegate ValueTask<OptimizedRoute> ReturningOptimizedRouteFunction();

        private async ValueTask<OptimizedRoute> TryCatch(
            ReturningOptimizedRouteFunction returningOptimizedRouteFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningOptimizedRouteFunction();
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested is false)
            {
                var timeoutException =
                    new TimeoutException("The dependency operation timed out.");

                var timeoutOsrmOptimizedRouteException =
                    new TimeoutOsrmOptimizedRouteException(
                        message: "Failed OSRM optimized route timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutOsrmOptimizedRouteException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullOsrmOptimizedRouteRequestException nullOsrmOptimizedRouteRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullOsrmOptimizedRouteRequestException);
            }
            catch (InvalidOsrmOptimizedRouteRequestException invalidOsrmOptimizedRouteRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidOsrmOptimizedRouteRequestException);
            }
            catch (RejectedOsrmOptimizedRouteException rejectedOsrmOptimizedRouteException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(rejectedOsrmOptimizedRouteException);
            }
            catch (HttpRequestException httpRequestException)
                when (httpRequestException.StatusCode is null
                    or HttpStatusCode.Unauthorized
                    or HttpStatusCode.Forbidden
                    or HttpStatusCode.NotFound)
            {
                var failedOsrmOptimizedRouteDependencyException =
                    new FailedOsrmOptimizedRouteDependencyException(
                        message: "Failed OSRM optimized route dependency error occurred, contact support.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogCriticalDependencyExceptionAsync(
                    failedOsrmOptimizedRouteDependencyException);
            }
            catch (HttpRequestException httpRequestException)
            {
                var failedOsrmOptimizedRouteDependencyException =
                    new FailedOsrmOptimizedRouteDependencyException(
                        message: "Failed OSRM optimized route dependency error occurred, contact support.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedOsrmOptimizedRouteDependencyException);
            }
            catch (JsonException jsonException)
            {
                var failedOsrmOptimizedRouteDependencyException =
                    new FailedOsrmOptimizedRouteDependencyException(
                        message: "Failed OSRM optimized route dependency error occurred, contact support.",
                        innerException: jsonException,
                        data: jsonException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedOsrmOptimizedRouteDependencyException);
            }
            catch (Exception exception)
            {
                var failedOsrmOptimizedRouteServiceException =
                    new FailedOsrmOptimizedRouteServiceException(
                        message: "Failed OSRM optimized route service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedOsrmOptimizedRouteServiceException);
            }
        }

        private async ValueTask<OsrmOptimizedRouteValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var osrmOptimizedRouteValidationException =
                new OsrmOptimizedRouteValidationException(
                    message: "OSRM optimized route validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(osrmOptimizedRouteValidationException);

            return osrmOptimizedRouteValidationException;
        }

        private async ValueTask<OsrmOptimizedRouteDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var osrmOptimizedRouteDependencyValidationException =
                new OsrmOptimizedRouteDependencyValidationException(
                    message: "OSRM optimized route dependency validation error occurred, " +
                        "fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(osrmOptimizedRouteDependencyValidationException);

            return osrmOptimizedRouteDependencyValidationException;
        }

        private async ValueTask<OsrmOptimizedRouteDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
            Xeption exception)
        {
            var osrmOptimizedRouteDependencyException =
                new OsrmOptimizedRouteDependencyException(
                    message: "OSRM optimized route dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogCriticalAsync(osrmOptimizedRouteDependencyException);

            return osrmOptimizedRouteDependencyException;
        }

        private async ValueTask<OsrmOptimizedRouteDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var osrmOptimizedRouteDependencyException =
                new OsrmOptimizedRouteDependencyException(
                    message: "OSRM optimized route dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(osrmOptimizedRouteDependencyException);

            return osrmOptimizedRouteDependencyException;
        }

        private async ValueTask<OsrmOptimizedRouteServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var osrmOptimizedRouteServiceException =
                new OsrmOptimizedRouteServiceException(
                    message: "OSRM optimized route service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(osrmOptimizedRouteServiceException);

            return osrmOptimizedRouteServiceException;
        }
    }
}
