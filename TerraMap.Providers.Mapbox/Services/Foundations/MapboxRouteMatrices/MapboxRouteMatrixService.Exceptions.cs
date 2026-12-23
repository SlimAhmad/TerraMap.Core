// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxRouteMatrices.Exceptions;
using Xeptions;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxRouteMatrices
{
    internal partial class MapboxRouteMatrixService
    {
        private delegate ValueTask<RouteMatrix> ReturningRouteMatrixFunction();

        private async ValueTask<RouteMatrix> TryCatch(
            ReturningRouteMatrixFunction returningRouteMatrixFunction)
        {
            try
            {
                return await returningRouteMatrixFunction();
            }
            catch (NullMapboxRouteMatrixRequestException nullMapboxRouteMatrixRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullMapboxRouteMatrixRequestException);
            }
            catch (InvalidMapboxRouteMatrixRequestException invalidMapboxRouteMatrixRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidMapboxRouteMatrixRequestException);
            }
            catch (RejectedMapboxRouteMatrixException rejectedMapboxRouteMatrixException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(rejectedMapboxRouteMatrixException);
            }
        }

        private async ValueTask<MapboxRouteMatrixValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var mapboxRouteMatrixValidationException =
                new MapboxRouteMatrixValidationException(
                    message: "Mapbox route matrix validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxRouteMatrixValidationException);

            return mapboxRouteMatrixValidationException;
        }

        private async ValueTask<MapboxRouteMatrixDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var mapboxRouteMatrixDependencyValidationException =
                new MapboxRouteMatrixDependencyValidationException(
                    message: "Mapbox route matrix dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxRouteMatrixDependencyValidationException);

            return mapboxRouteMatrixDependencyValidationException;
        }
    }
}
