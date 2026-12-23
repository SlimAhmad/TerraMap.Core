// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using TerraMap.Abstractions.Addresses;
using TerraMap.Providers.Nominatim.Models.Services.Foundations.NominatimAddresses.Exceptions;
using Xeptions;

namespace TerraMap.Providers.Nominatim.Services.Foundations.NominatimAddresses
{
    internal partial class NominatimAddressService
    {
        private delegate ValueTask<List<Address>> ReturningAddressesFunction();

        private async ValueTask<List<Address>> TryCatch(
            ReturningAddressesFunction returningAddressesFunction)
        {
            try
            {
                return await returningAddressesFunction();
            }
            catch (NullNominatimAddressRequestException nullNominatimAddressRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullNominatimAddressRequestException);
            }
            catch (InvalidNominatimAddressRequestException invalidNominatimAddressRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidNominatimAddressRequestException);
            }
            catch (HttpRequestException httpRequestException)
                when (httpRequestException.StatusCode is HttpStatusCode.BadRequest
                    or HttpStatusCode.UnprocessableEntity)
            {
                var rejectedNominatimAddressException =
                    new RejectedNominatimAddressException(
                        message: "Nominatim address request was rejected by the server, fix the errors and try again.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(rejectedNominatimAddressException);
            }
        }

        private async ValueTask<NominatimAddressValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var nominatimAddressValidationException =
                new NominatimAddressValidationException(
                    message: "Nominatim address validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(nominatimAddressValidationException);

            return nominatimAddressValidationException;
        }

        private async ValueTask<NominatimAddressDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var nominatimAddressDependencyValidationException =
                new NominatimAddressDependencyValidationException(
                    message: "Nominatim address dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(nominatimAddressDependencyValidationException);

            return nominatimAddressDependencyValidationException;
        }
    }
}
