// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using TerraMap.Abstractions.Places;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxPlaces.Exceptions;
using Xeptions;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxPlaces
{
    internal partial class MapboxPlaceService
    {
        private delegate ValueTask<List<Place>> ReturningPlacesFunction();

        private async ValueTask<List<Place>> TryCatch(
            ReturningPlacesFunction returningPlacesFunction)
        {
            try
            {
                return await returningPlacesFunction();
            }
            catch (NullMapboxPlaceRequestException nullMapboxPlaceRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullMapboxPlaceRequestException);
            }
            catch (InvalidMapboxPlaceRequestException invalidMapboxPlaceRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidMapboxPlaceRequestException);
            }
            catch (RejectedMapboxPlaceException rejectedMapboxPlaceException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(rejectedMapboxPlaceException);
            }
        }

        private async ValueTask<MapboxPlaceValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var mapboxPlaceValidationException =
                new MapboxPlaceValidationException(
                    message: "Mapbox place validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxPlaceValidationException);

            return mapboxPlaceValidationException;
        }

        private async ValueTask<MapboxPlaceDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var mapboxPlaceDependencyValidationException =
                new MapboxPlaceDependencyValidationException(
                    message: "Mapbox place dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapboxPlaceDependencyValidationException);

            return mapboxPlaceDependencyValidationException;
        }
    }
}
