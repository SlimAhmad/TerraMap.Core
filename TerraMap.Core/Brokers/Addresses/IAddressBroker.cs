// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Addresses;

namespace TerraMap.Core.Brokers.Addresses
{
    internal interface IAddressBroker
    {
        ValueTask<AddressCapabilities> GetAddressCapabilitiesAsync(CancellationToken cancellationToken = default);

        ValueTask<List<Address>> GetAddressesAsync(
            AddressRequest addressRequest,
            CancellationToken cancellationToken = default);
    }
}
