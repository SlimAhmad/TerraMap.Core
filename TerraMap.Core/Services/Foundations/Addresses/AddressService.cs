// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Addresses;
using TerraMap.Core.Brokers.Addresses;
using TerraMap.Core.Brokers.Loggings;

namespace TerraMap.Core.Services.Foundations.Addresses
{
    internal partial class AddressService : IAddressService
    {
        private readonly IAddressBroker addressBroker;
        private readonly ILoggingBroker loggingBroker;

        public AddressService(IAddressBroker addressBroker, ILoggingBroker loggingBroker)
        {
            this.addressBroker = addressBroker;
            this.loggingBroker = loggingBroker;
        }

        public async ValueTask<List<Address>> RetrieveAddressesAsync(
            AddressRequest addressRequest,
            CancellationToken cancellationToken = default)
        {
            AddressCapabilities addressCapabilities =
                await this.addressBroker.GetAddressCapabilitiesAsync(cancellationToken);

            List<Address> addresses =
                await this.addressBroker.GetAddressesAsync(addressRequest, cancellationToken);

            return addresses;
        }
    }
}
