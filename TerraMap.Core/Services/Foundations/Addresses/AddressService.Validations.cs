// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Addresses;
using TerraMap.Core.Models.Services.Foundations.Addresses.Exceptions;

namespace TerraMap.Core.Services.Foundations.Addresses
{
    internal partial class AddressService
    {
        private static void ValidateAddressRequestOnRetrieve(AddressRequest addressRequest)
        {
            ValidateAddressRequestIsNotNull(addressRequest);
        }

        private static void ValidateAddressRequestIsNotNull(AddressRequest addressRequest)
        {
            if (addressRequest is null)
            {
                throw new NullAddressRequestException(message: "Address request is null.");
            }
        }
    }
}
