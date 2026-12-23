// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using TerraMap.Abstractions.Places;
using TerraMap.Providers.Nominatim.Models.Services.Foundations.NominatimPlaces.Exceptions;
using Xeptions;

namespace TerraMap.Providers.Nominatim.Services.Foundations.NominatimPlaces
{
    internal partial class NominatimPlaceService
    {
        private delegate ValueTask<List<Place>> ReturningPlacesFunction();

        private async ValueTask<List<Place>> TryCatch(
            ReturningPlacesFunction returningPlacesFunction)
        {
            try
            {
                return await returningPlacesFunction();
            }
            catch (NullNominatimPlaceRequestException nullNominatimPlaceRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullNominatimPlaceRequestException);
            }
            catch (InvalidNominatimPlaceRequestException invalidNominatimPlaceRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidNominatimPlaceRequestException);
            }
        }

        private async ValueTask<NominatimPlaceValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var nominatimPlaceValidationException =
                new NominatimPlaceValidationException(
                    message: "Nominatim place validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(nominatimPlaceValidationException);

            return nominatimPlaceValidationException;
        }
    }
}
