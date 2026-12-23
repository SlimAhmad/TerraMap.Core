// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Addresses;

namespace TerraMap.Providers.Nominatim.Services.Foundations.NominatimAddresses
{
    internal interface INominatimAddressService
    {
        ValueTask<List<Address>> RetrieveAddressesAsync(
            AddressRequest addressRequest,
            CancellationToken cancellationToken = default);
    }
}
