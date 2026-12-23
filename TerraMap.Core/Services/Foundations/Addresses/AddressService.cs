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

        public ValueTask<List<Address>> RetrieveAddressesAsync(
            AddressRequest addressRequest,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateAddressRequestOnRetrieve(addressRequest);

            AddressCapabilities addressCapabilities =
                await this.addressBroker.GetAddressCapabilitiesAsync(cancellationToken);

            ValidateAddressRequestIsSupported(addressRequest, addressCapabilities);

            List<Address> addresses =
                await this.addressBroker.GetAddressesAsync(addressRequest, cancellationToken);

            return addresses;
        }, cancellationToken);
    }
}
