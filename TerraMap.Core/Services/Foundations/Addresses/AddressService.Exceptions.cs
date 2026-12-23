// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using TerraMap.Abstractions.Addresses;
using TerraMap.Core.Models.Services.Foundations.Addresses.Exceptions;
using Xeptions;

namespace TerraMap.Core.Services.Foundations.Addresses
{
    internal partial class AddressService
    {
        private delegate ValueTask<List<Address>> ReturningAddressesFunction();

        private async ValueTask<List<Address>> TryCatch(
            ReturningAddressesFunction returningAddressesFunction)
        {
            try
            {
                return await returningAddressesFunction();
            }
            catch (NullAddressRequestException nullAddressRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullAddressRequestException);
            }
            catch (InvalidAddressRequestException invalidAddressRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidAddressRequestException);
            }
            catch (NotSupportedAddressException notSupportedAddressException)
            {
                throw await CreateAndLogValidationExceptionAsync(notSupportedAddressException);
            }
        }

        private async ValueTask<AddressValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var addressValidationException =
                new AddressValidationException(
                    message: "Address validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(addressValidationException);

            return addressValidationException;
        }
    }
}
