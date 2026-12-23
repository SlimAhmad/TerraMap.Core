// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Addresses;
using TerraMap.Providers.Nominatim.Brokers.Loggings;
using TerraMap.Providers.Nominatim.Brokers.Nominatims;

namespace TerraMap.Providers.Nominatim.Services.Foundations.NominatimAddresses
{
    internal partial class NominatimAddressService : INominatimAddressService
    {
        private readonly INominatimBroker nominatimBroker;
        private readonly ILoggingBroker loggingBroker;

        public NominatimAddressService(INominatimBroker nominatimBroker, ILoggingBroker loggingBroker)
        {
            this.nominatimBroker = nominatimBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<List<Address>> RetrieveAddressesAsync(
            AddressRequest addressRequest,
            CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
