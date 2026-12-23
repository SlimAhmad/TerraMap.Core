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
        public async Task ShouldRetrievePlacesAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            PlaceRequest inputPlaceRequest = CreateRandomPlaceRequest();
            List<Place> retrievedPlaces = CreateRandomPlaces();
            List<Place> expectedPlaces = retrievedPlaces.DeepClone();

            this.placeServiceMock.Setup(service =>
                service.RetrievePlacesAsync(inputPlaceRequest, cancellationToken))
                    .ReturnsAsync(retrievedPlaces);

            // when
            List<Place> actualPlaces =
                await this.placeOrchestrationService.RetrievePlacesAsync(
                    inputPlaceRequest,
                    cancellationToken);

            // then
            actualPlaces.Should().BeEquivalentTo(expectedPlaces);

            this.placeServiceMock.Verify(service =>
                service.RetrievePlacesAsync(inputPlaceRequest, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
