// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using TerraMap.Abstractions.RouteMatrices;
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
    }
}
