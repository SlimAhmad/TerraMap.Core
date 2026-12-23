// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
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
            ReturningMatchedRoutesFunction returningMatchedRoutesFunction)
        {
            try
            {
                return await returningMatchedRoutesFunction();
            }
            catch (NullOsrmMatchedRouteRequestException nullOsrmMatchedRouteRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullOsrmMatchedRouteRequestException);
            }
            catch (InvalidOsrmMatchedRouteRequestException invalidOsrmMatchedRouteRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidOsrmMatchedRouteRequestException);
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
    }
}
