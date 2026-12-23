// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using TerraMap.Abstractions.Places;
using TerraMap.Core.Models.Services.Foundations.Places.Exceptions;
using Xeptions;

namespace TerraMap.Core.Services.Foundations.Places
{
    internal partial class PlaceService
    {
        private delegate ValueTask<List<Place>> ReturningPlacesFunction();

        private async ValueTask<List<Place>> TryCatch(
            ReturningPlacesFunction returningPlacesFunction)
        {
            try
            {
                return await returningPlacesFunction();
            }
            catch (NullPlaceRequestException nullPlaceRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullPlaceRequestException);
            }
            catch (InvalidPlaceRequestException invalidPlaceRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidPlaceRequestException);
            }
            catch (NotSupportedPlaceException notSupportedPlaceException)
            {
                throw await CreateAndLogValidationExceptionAsync(notSupportedPlaceException);
            }
        }

        private async ValueTask<PlaceValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var placeValidationException =
                new PlaceValidationException(
                    message: "Place validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(placeValidationException);

            return placeValidationException;
        }
    }
}
