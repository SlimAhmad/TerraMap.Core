// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Abstractions.RouteMatrices.Exceptions;
using TerraMap.Core.Models.Services.Foundations.RouteMatrices.Exceptions;
using Xeptions;

namespace TerraMap.Core.Services.Foundations.RouteMatrices
{
    internal partial class RouteMatrixService
    {
        private delegate ValueTask<RouteMatrix> ReturningRouteMatrixFunction();

        private async ValueTask<RouteMatrix> TryCatch(
            ReturningRouteMatrixFunction returningRouteMatrixFunction)
        {
            try
            {
                return await returningRouteMatrixFunction();
            }
            catch (NullRouteMatrixRequestException nullRouteMatrixRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullRouteMatrixRequestException);
            }
            catch (InvalidRouteMatrixRequestException invalidRouteMatrixRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidRouteMatrixRequestException);
            }
            catch (NotSupportedRouteMatrixException notSupportedRouteMatrixException)
            {
                throw await CreateAndLogValidationExceptionAsync(notSupportedRouteMatrixException);
            }
            catch (Exception exception)
                when (exception is IRouteMatrixProviderValidationException)
            {
                var rejectedRouteMatrixException =
                    new RejectedRouteMatrixException(
                        message: "Route matrix request was rejected by the provider, fix the errors and try again.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(rejectedRouteMatrixException);
            }
        }

        private async ValueTask<RouteMatrixValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var routeMatrixValidationException =
                new RouteMatrixValidationException(
                    message: "Route matrix validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(routeMatrixValidationException);

            return routeMatrixValidationException;
        }

        private async ValueTask<RouteMatrixDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var routeMatrixDependencyValidationException =
                new RouteMatrixDependencyValidationException(
                    message: "Route matrix dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(routeMatrixDependencyValidationException);

            return routeMatrixDependencyValidationException;
        }
    }
}
