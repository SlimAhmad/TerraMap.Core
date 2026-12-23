// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmRoutes.Exceptions;
using Xeptions;

namespace TerraMap.Providers.Osrm.Services.Foundations.OsrmRoutes
{
    internal partial class OsrmRouteService
    {
        private delegate ValueTask<List<Route>> ReturningRoutesFunction();

        private async ValueTask<List<Route>> TryCatch(
            ReturningRoutesFunction returningRoutesFunction)
        {
            try
            {
                return await returningRoutesFunction();
            }
            catch (NullOsrmRouteRequestException nullOsrmRouteRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullOsrmRouteRequestException);
            }
            catch (InvalidOsrmRouteRequestException invalidOsrmRouteRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidOsrmRouteRequestException);
            }
            catch (RejectedOsrmRouteException rejectedOsrmRouteException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(rejectedOsrmRouteException);
            }
        }

        private async ValueTask<OsrmRouteValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var osrmRouteValidationException =
                new OsrmRouteValidationException(
                    message: "OSRM route validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(osrmRouteValidationException);

            return osrmRouteValidationException;
        }

        private async ValueTask<OsrmRouteDependencyValidationException> CreateAndLogDependencyValidationExceptionAsync(
            Xeption exception)
        {
            var osrmRouteDependencyValidationException =
                new OsrmRouteDependencyValidationException(
                    message: "OSRM route dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(osrmRouteDependencyValidationException);

            return osrmRouteDependencyValidationException;
        }
    }
}
