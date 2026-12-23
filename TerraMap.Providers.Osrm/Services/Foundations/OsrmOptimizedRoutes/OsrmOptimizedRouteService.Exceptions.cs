// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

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
            ReturningOptimizedRouteFunction returningOptimizedRouteFunction)
        {
            try
            {
                return await returningOptimizedRouteFunction();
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
    }
}
