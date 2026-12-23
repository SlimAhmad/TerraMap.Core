// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.OptimizedRoutes;
using TerraMap.Abstractions.OptimizedRoutes.Exceptions;
using TerraMap.Core.Models.Services.Foundations.OptimizedRoutes.Exceptions;
using Xeptions;

namespace TerraMap.Core.Services.Foundations.OptimizedRoutes
{
    internal partial class OptimizedRouteService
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

                var timeoutOptimizedRouteException =
                    new TimeoutOptimizedRouteException(
                        message: "Failed optimized route timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutOptimizedRouteException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullOptimizedRouteRequestException nullOptimizedRouteRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullOptimizedRouteRequestException);
            }
            catch (InvalidOptimizedRouteRequestException invalidOptimizedRouteRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidOptimizedRouteRequestException);
            }
            catch (NotSupportedOptimizedRouteException notSupportedOptimizedRouteException)
            {
                throw await CreateAndLogValidationExceptionAsync(notSupportedOptimizedRouteException);
            }
            catch (NotFoundOptimizedRouteException notFoundOptimizedRouteException)
            {
                throw await CreateAndLogValidationExceptionAsync(notFoundOptimizedRouteException);
            }
            catch (Exception exception)
                when (exception is IOptimizedRouteProviderValidationException)
            {
                var rejectedOptimizedRouteException =
                    new RejectedOptimizedRouteException(
                        message: "Optimized route request was rejected by the provider, fix the errors and try again.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(rejectedOptimizedRouteException);
            }
            catch (Exception exception)
                when (exception is IOptimizedRouteProviderDependencyException
                    or IOptimizedRouteProviderServiceException)
            {
                var failedOptimizedRouteDependencyException =
                    new FailedOptimizedRouteDependencyException(
                        message: "Failed optimized route dependency error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogDependencyExceptionAsync(failedOptimizedRouteDependencyException);
            }
            catch (Exception exception)
            {
                var failedOptimizedRouteServiceException =
                    new FailedOptimizedRouteServiceException(
                        message: "Failed optimized route service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedOptimizedRouteServiceException);
            }
        }

        private async ValueTask<OptimizedRouteValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var optimizedRouteValidationException =
                new OptimizedRouteValidationException(
                    message: "Optimized route validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(optimizedRouteValidationException);

            return optimizedRouteValidationException;
        }

        private async ValueTask<OptimizedRouteDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var optimizedRouteDependencyValidationException =
                new OptimizedRouteDependencyValidationException(
                    message: "Optimized route dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(optimizedRouteDependencyValidationException);

            return optimizedRouteDependencyValidationException;
        }

        private async ValueTask<OptimizedRouteDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var optimizedRouteDependencyException =
                new OptimizedRouteDependencyException(
                    message: "Optimized route dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(optimizedRouteDependencyException);

            return optimizedRouteDependencyException;
        }

        private async ValueTask<OptimizedRouteServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var optimizedRouteServiceException =
                new OptimizedRouteServiceException(
                    message: "Optimized route service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(optimizedRouteServiceException);

            return optimizedRouteServiceException;
        }
    }
}
