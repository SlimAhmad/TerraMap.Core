// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.Addresses;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.Addresses
{
    public partial class AddressServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveAddressesAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            AddressRequest inputAddressRequest = CreateRandomAddressRequest();
            List<Address> randomAddresses = CreateRandomAddresses();
            List<Address> retrievedAddresses = randomAddresses;
            List<Address> expectedAddresses = retrievedAddresses.DeepClone();
            SetupCapabilities(CreateAddressCapabilities());

            this.addressBrokerMock.Setup(broker =>
                broker.GetAddressesAsync(inputAddressRequest, cancellationToken))
                    .ReturnsAsync(retrievedAddresses);

            // when
            List<Address> actualAddresses =
                await this.addressService.RetrieveAddressesAsync(inputAddressRequest, cancellationToken);

            // then
            actualAddresses.Should().BeEquivalentTo(expectedAddresses);
            VerifyCapabilitiesCall();

            this.addressBrokerMock.Verify(broker =>
                broker.GetAddressesAsync(inputAddressRequest, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
