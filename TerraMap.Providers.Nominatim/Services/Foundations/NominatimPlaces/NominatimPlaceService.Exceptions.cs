// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Net;
using System.Net.Http;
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
            catch (HttpRequestException httpRequestException)
                when (httpRequestException.StatusCode is HttpStatusCode.BadRequest
                    or HttpStatusCode.UnprocessableEntity)
            {
                var rejectedNominatimPlaceException =
                    new RejectedNominatimPlaceException(
                        message: "Nominatim place request was rejected by the server, fix the errors and try again.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(rejectedNominatimPlaceException);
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

        private async ValueTask<NominatimPlaceDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var nominatimPlaceDependencyValidationException =
                new NominatimPlaceDependencyValidationException(
                    message: "Nominatim place dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(nominatimPlaceDependencyValidationException);

            return nominatimPlaceDependencyValidationException;
        }
    }
}
