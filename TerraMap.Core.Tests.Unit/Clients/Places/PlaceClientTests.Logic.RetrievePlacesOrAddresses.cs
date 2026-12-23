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
        public async Task ShouldRetrievePlacesOrAddressesAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            PlaceRequest inputPlaceRequest = new Filler<PlaceRequest>().Create();
            List<Place> returnedValue = new Filler<Place>().Create(count: 3).ToList();
            List<Place> expectedValue = returnedValue.DeepClone();

            this.placeOrchestrationServiceMock.Setup(service =>
                service.RetrievePlacesOrAddressesAsync(inputPlaceRequest, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            List<Place> actualValue =
                await this.placeClient.RetrievePlacesOrAddressesAsync(inputPlaceRequest, cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.placeOrchestrationServiceMock.Verify(service =>
                service.RetrievePlacesOrAddressesAsync(inputPlaceRequest, cancellationToken),
                    Times.Once);

            this.placeOrchestrationServiceMock.VerifyNoOtherCalls();
        }
    }
}
