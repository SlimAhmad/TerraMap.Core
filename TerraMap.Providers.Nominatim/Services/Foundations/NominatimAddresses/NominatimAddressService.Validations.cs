// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Addresses;
using TerraMap.Providers.Nominatim.Models.Services.Foundations.NominatimAddresses.Exceptions;

namespace TerraMap.Providers.Nominatim.Services.Foundations.NominatimAddresses
{
    internal partial class NominatimAddressService
    {
        private static void ValidateAddressRequestIsNotNull(AddressRequest addressRequest)
        {
            if (addressRequest is null)
            {
                throw new NullNominatimAddressRequestException(message: "Nominatim address request is null.");
            }
        }

        private static void ValidateAddressRequestOnRetrieve(AddressRequest addressRequest)
        {
            ValidateAddressRequestIsNotNull(addressRequest);
        }
    }
}
