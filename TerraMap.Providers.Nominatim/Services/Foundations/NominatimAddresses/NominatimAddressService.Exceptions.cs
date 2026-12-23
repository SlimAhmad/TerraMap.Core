// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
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
    }
}
