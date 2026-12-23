// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Valhalla.Models.Services.Foundations.ValhallaRoutes.Exceptions;
using Xeptions;

namespace TerraMap.Providers.Valhalla.Services.Foundations.ValhallaRoutes
{
    internal partial class ValhallaRouteService
    {
        private delegate ValueTask<List<Route>> ReturningRoutesFunction();

        private async ValueTask<List<Route>> TryCatch(
            ReturningRoutesFunction returningRoutesFunction)
        {
            try
            {
                return await returningRoutesFunction();
            }
            catch (NullValhallaRouteRequestException nullValhallaRouteRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullValhallaRouteRequestException);
            }
            catch (InvalidValhallaRouteRequestException invalidValhallaRouteRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidValhallaRouteRequestException);
            }
        }

        private async ValueTask<ValhallaRouteValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var valhallaRouteValidationException =
                new ValhallaRouteValidationException(
                    message: "Valhalla route validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(valhallaRouteValidationException);

            return valhallaRouteValidationException;
        }
    }
}
