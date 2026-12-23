// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using TerraMap.Abstractions.MatchedRoutes;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxMatchedRoutes.Exceptions;
using Xeptions;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxMatchedRoutes
{
    internal partial class MapboxMatchedRouteService
    {
        private delegate ValueTask<List<MatchedRoute>> ReturningMatchedRoutesFunction();

        private async ValueTask<List<MatchedRoute>> TryCatch(
            ReturningMatchedRoutesFunction returningMatchedRoutesFunction)
        {
            try
            {
                return await returningMatchedRoutesFunction();
            }
            catch (NullMapboxMatchedRouteRequestException nullMapboxMatchedRouteRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullMapboxMatchedRouteRequestException);
            }
            catch (InvalidMapboxMatchedRouteRequestException invalidMapboxMatchedRouteRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidMapboxMatchedRouteRequestException);
            }
            catch (RejectedMapboxMatchedRouteException rejectedMapboxMatchedRouteException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(rejectedMapboxMatchedRouteException);
            }
        }

        private async ValueTask<MapboxMatchedRouteValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var mapboxMatchedRouteValidationException =
                new MapboxMatchedRouteValidationException(
                    message: "Mapbox matched route validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxMatchedRouteValidationException);

            return mapboxMatchedRouteValidationException;
        }

        private async ValueTask<MapboxMatchedRouteDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var mapboxMatchedRouteDependencyValidationException =
                new MapboxMatchedRouteDependencyValidationException(
                    message: "Mapbox matched route dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxMatchedRouteDependencyValidationException);

            return mapboxMatchedRouteDependencyValidationException;
        }
    }
}
