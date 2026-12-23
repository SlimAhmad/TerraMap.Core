// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.Addresses;
using TerraMap.Abstractions.Places;

namespace TerraMap.Core.Tests.Unit.Services.Orchestrations.Places
{
    public partial class PlaceOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveAddressesAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            AddressRequest inputAddressRequest = CreateRandomAddressRequest();
            List<Address> retrievedAddresses = CreateRandomAddresses();
            List<Address> expectedAddresses = retrievedAddresses.DeepClone();

            this.addressServiceMock.Setup(service =>
                service.RetrieveAddressesAsync(inputAddressRequest, cancellationToken))
                    .ReturnsAsync(retrievedAddresses);

            // when
            List<Address> actualAddresses =
                await this.placeOrchestrationService.RetrieveAddressesAsync(
                    inputAddressRequest,
                    cancellationToken);

            // then
            actualAddresses.Should().BeEquivalentTo(expectedAddresses);

            this.addressServiceMock.Verify(service =>
                service.RetrieveAddressesAsync(inputAddressRequest, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
