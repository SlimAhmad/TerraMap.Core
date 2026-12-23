// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using TerraMap.Abstractions.OptimizedRoutes;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxOptimizedRoutes.Exceptions;
using Xeptions;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxOptimizedRoutes
{
    internal partial class MapboxOptimizedRouteService
    {
        private delegate ValueTask<OptimizedRoute> ReturningOptimizedRouteFunction();

        private async ValueTask<OptimizedRoute> TryCatch(
            ReturningOptimizedRouteFunction returningOptimizedRouteFunction)
        {
            try
            {
                return await returningOptimizedRouteFunction();
            }
            catch (NullMapboxOptimizedRouteRequestException nullMapboxOptimizedRouteRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullMapboxOptimizedRouteRequestException);
            }
            catch (InvalidMapboxOptimizedRouteRequestException invalidMapboxOptimizedRouteRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidMapboxOptimizedRouteRequestException);
            }
            catch (RejectedMapboxOptimizedRouteException rejectedMapboxOptimizedRouteException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(rejectedMapboxOptimizedRouteException);
            }
        }

        private async ValueTask<MapboxOptimizedRouteValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var mapboxOptimizedRouteValidationException =
                new MapboxOptimizedRouteValidationException(
                    message: "Mapbox optimized route validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxOptimizedRouteValidationException);

            return mapboxOptimizedRouteValidationException;
        }

        private async ValueTask<MapboxOptimizedRouteDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var mapboxOptimizedRouteDependencyValidationException =
                new MapboxOptimizedRouteDependencyValidationException(
                    message: "Mapbox optimized route dependency validation error occurred, " +
                        "fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxOptimizedRouteDependencyValidationException);

            return mapboxOptimizedRouteDependencyValidationException;
        }
    }
}
