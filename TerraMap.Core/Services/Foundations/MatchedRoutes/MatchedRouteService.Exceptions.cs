// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.MatchedRoutes;
using TerraMap.Abstractions.MatchedRoutes.Exceptions;
using TerraMap.Core.Models.Services.Foundations.MatchedRoutes.Exceptions;
using Xeptions;

namespace TerraMap.Core.Services.Foundations.MatchedRoutes
{
    internal partial class MatchedRouteService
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

                var timeoutMatchedRouteException =
                    new TimeoutMatchedRouteException(
                        message: "Failed matched route timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutMatchedRouteException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullMatchedRouteRequestException nullMatchedRouteRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullMatchedRouteRequestException);
            }
            catch (InvalidMatchedRouteRequestException invalidMatchedRouteRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidMatchedRouteRequestException);
            }
            catch (NotSupportedMatchedRouteException notSupportedMatchedRouteException)
            {
                throw await CreateAndLogValidationExceptionAsync(notSupportedMatchedRouteException);
            }
            catch (NotFoundMatchedRouteException notFoundMatchedRouteException)
            {
                throw await CreateAndLogValidationExceptionAsync(notFoundMatchedRouteException);
            }
            catch (Exception exception)
                when (exception is IMatchedRouteProviderValidationException)
            {
                var rejectedMatchedRouteException =
                    new RejectedMatchedRouteException(
                        message: "Matched route request was rejected by the provider, fix the errors and try again.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(rejectedMatchedRouteException);
            }
            catch (Exception exception)
                when (exception is IMatchedRouteProviderDependencyException or IMatchedRouteProviderServiceException)
            {
                var failedMatchedRouteDependencyException =
                    new FailedMatchedRouteDependencyException(
                        message: "Failed matched route dependency error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogDependencyExceptionAsync(failedMatchedRouteDependencyException);
            }
            catch (Exception exception)
            {
                var failedMatchedRouteServiceException =
                    new FailedMatchedRouteServiceException(
                        message: "Failed matched route service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedMatchedRouteServiceException);
            }
        }

        private async ValueTask<MatchedRouteValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var matchedRouteValidationException =
                new MatchedRouteValidationException(
                    message: "Matched route validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(matchedRouteValidationException);

            return matchedRouteValidationException;
        }

        private async ValueTask<MatchedRouteDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var matchedRouteDependencyValidationException =
                new MatchedRouteDependencyValidationException(
                    message: "Matched route dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(matchedRouteDependencyValidationException);

            return matchedRouteDependencyValidationException;
        }

        private async ValueTask<MatchedRouteDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var matchedRouteDependencyException =
                new MatchedRouteDependencyException(
                    message: "Matched route dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(matchedRouteDependencyException);

            return matchedRouteDependencyException;
        }

        private async ValueTask<MatchedRouteServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var matchedRouteServiceException =
                new MatchedRouteServiceException(
                    message: "Matched route service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(matchedRouteServiceException);

            return matchedRouteServiceException;
        }
    }
}
