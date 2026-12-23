// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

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
            ReturningRouteMatrixFunction returningRouteMatrixFunction)
        {
            try
            {
                return await returningRouteMatrixFunction();
            }
            catch (NullOsrmRouteMatrixRequestException nullOsrmRouteMatrixRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullOsrmRouteMatrixRequestException);
            }
            catch (InvalidOsrmRouteMatrixRequestException invalidOsrmRouteMatrixRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidOsrmRouteMatrixRequestException);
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
    }
}
