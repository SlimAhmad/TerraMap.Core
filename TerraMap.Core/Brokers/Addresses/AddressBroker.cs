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
    internal class AddressBroker : IAddressBroker
    {
        private readonly IAddressProvider addressProvider;

        public AddressBroker(IAddressProvider addressProvider = null) =>
            this.addressProvider = addressProvider;

        public async ValueTask<AddressCapabilities> GetAddressCapabilitiesAsync(
            CancellationToken cancellationToken = default)
        {
            return this.addressProvider?.Capabilities;
        }

        public async ValueTask<List<Address>> GetAddressesAsync(
            AddressRequest addressRequest,
            CancellationToken cancellationToken = default)
        {
            return await this.addressProvider.GetAddressesAsync(addressRequest, cancellationToken);
        }
    }
}
