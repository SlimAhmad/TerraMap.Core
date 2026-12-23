// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxRoutes.Exceptions;
using Xeptions;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxRoutes
{
    internal partial class MapboxRouteService
    {
        private delegate ValueTask<List<Route>> ReturningRoutesFunction();

        private async ValueTask<List<Route>> TryCatch(
            ReturningRoutesFunction returningRoutesFunction)
        {
            try
            {
                return await returningRoutesFunction();
            }
            catch (NullMapboxRouteRequestException nullMapboxRouteRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullMapboxRouteRequestException);
            }
            catch (InvalidMapboxRouteRequestException invalidMapboxRouteRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidMapboxRouteRequestException);
            }
            catch (RejectedMapboxRouteException rejectedMapboxRouteException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(rejectedMapboxRouteException);
            }
        }

        private async ValueTask<MapboxRouteValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var mapboxRouteValidationException =
                new MapboxRouteValidationException(
                    message: "Mapbox route validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxRouteValidationException);

            return mapboxRouteValidationException;
        }

        private async ValueTask<MapboxRouteDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var mapboxRouteDependencyValidationException =
                new MapboxRouteDependencyValidationException(
                    message: "Mapbox route dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxRouteDependencyValidationException);

            return mapboxRouteDependencyValidationException;
        }
    }
}
