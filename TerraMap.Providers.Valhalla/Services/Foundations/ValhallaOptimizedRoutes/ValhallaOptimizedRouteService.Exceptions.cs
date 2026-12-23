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
using TerraMap.Providers.Valhalla.Models.Services.Foundations.ValhallaOptimizedRoutes.Exceptions;
using Xeptions;

namespace TerraMap.Providers.Valhalla.Services.Foundations.ValhallaOptimizedRoutes
{
    internal partial class ValhallaOptimizedRouteService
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

                var timeoutValhallaOptimizedRouteException =
                    new TimeoutValhallaOptimizedRouteException(
                        message: "Failed Valhalla optimized route timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutValhallaOptimizedRouteException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullValhallaOptimizedRouteRequestException nullValhallaOptimizedRouteRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullValhallaOptimizedRouteRequestException);
            }
            catch (InvalidValhallaOptimizedRouteRequestException invalidValhallaOptimizedRouteRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidValhallaOptimizedRouteRequestException);
            }
            catch (RejectedValhallaOptimizedRouteException rejectedValhallaOptimizedRouteException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(rejectedValhallaOptimizedRouteException);
            }
            catch (HttpRequestException httpRequestException)
                when (httpRequestException.StatusCode is null
                    or HttpStatusCode.Unauthorized
                    or HttpStatusCode.Forbidden
                    or HttpStatusCode.NotFound)
            {
                var failedValhallaOptimizedRouteDependencyException =
                    new FailedValhallaOptimizedRouteDependencyException(
                        message: "Failed Valhalla optimized route dependency error occurred, contact support.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogCriticalDependencyExceptionAsync(
                    failedValhallaOptimizedRouteDependencyException);
            }
            catch (HttpRequestException httpRequestException)
            {
                var failedValhallaOptimizedRouteDependencyException =
                    new FailedValhallaOptimizedRouteDependencyException(
                        message: "Failed Valhalla optimized route dependency error occurred, contact support.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedValhallaOptimizedRouteDependencyException);
            }
            catch (JsonException jsonException)
            {
                var failedValhallaOptimizedRouteDependencyException =
                    new FailedValhallaOptimizedRouteDependencyException(
                        message: "Failed Valhalla optimized route dependency error occurred, contact support.",
                        innerException: jsonException,
                        data: jsonException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedValhallaOptimizedRouteDependencyException);
            }
            catch (Exception exception)
            {
                var failedValhallaOptimizedRouteServiceException =
                    new FailedValhallaOptimizedRouteServiceException(
                        message: "Failed Valhalla optimized route service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedValhallaOptimizedRouteServiceException);
            }
        }

        private async ValueTask<ValhallaOptimizedRouteValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var valhallaOptimizedRouteValidationException =
                new ValhallaOptimizedRouteValidationException(
                    message: "Valhalla optimized route validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(valhallaOptimizedRouteValidationException);

            return valhallaOptimizedRouteValidationException;
        }

        private async ValueTask<ValhallaOptimizedRouteDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var valhallaOptimizedRouteDependencyValidationException =
                new ValhallaOptimizedRouteDependencyValidationException(
                    message: "Valhalla optimized route dependency validation error occurred, " +
                        "fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(valhallaOptimizedRouteDependencyValidationException);

            return valhallaOptimizedRouteDependencyValidationException;
        }

        private async ValueTask<ValhallaOptimizedRouteDependencyException>
            CreateAndLogCriticalDependencyExceptionAsync(Xeption exception)
        {
            var valhallaOptimizedRouteDependencyException =
                new ValhallaOptimizedRouteDependencyException(
                    message: "Valhalla optimized route dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogCriticalAsync(valhallaOptimizedRouteDependencyException);

            return valhallaOptimizedRouteDependencyException;
        }

        private async ValueTask<ValhallaOptimizedRouteDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var valhallaOptimizedRouteDependencyException =
                new ValhallaOptimizedRouteDependencyException(
                    message: "Valhalla optimized route dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(valhallaOptimizedRouteDependencyException);

            return valhallaOptimizedRouteDependencyException;
        }

        private async ValueTask<ValhallaOptimizedRouteServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var valhallaOptimizedRouteServiceException =
                new ValhallaOptimizedRouteServiceException(
                    message: "Valhalla optimized route service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(valhallaOptimizedRouteServiceException);

            return valhallaOptimizedRouteServiceException;
        }
    }
}
