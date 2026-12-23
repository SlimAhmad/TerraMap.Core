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
using Tynamix.ObjectFiller;

namespace TerraMap.Core.Tests.Unit.Clients.Places
{
    public partial class PlaceClientTests
    {
        [Fact]
        public async Task ShouldRetrieveAddressesAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            AddressRequest inputAddressRequest = new Filler<AddressRequest>().Create();
            List<Address> returnedValue = new Filler<Address>().Create(count: 3).ToList();
            List<Address> expectedValue = returnedValue.DeepClone();

            this.placeOrchestrationServiceMock.Setup(service =>
                service.RetrieveAddressesAsync(inputAddressRequest, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            List<Address> actualValue =
                await this.placeClient.RetrieveAddressesAsync(inputAddressRequest, cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.placeOrchestrationServiceMock.Verify(service =>
                service.RetrieveAddressesAsync(inputAddressRequest, cancellationToken),
                    Times.Once);

            this.placeOrchestrationServiceMock.VerifyNoOtherCalls();
        }
    }
}
