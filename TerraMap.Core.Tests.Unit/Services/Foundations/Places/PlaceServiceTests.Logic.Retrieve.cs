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
using TerraMap.Abstractions.Places;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.Places
{
    public partial class PlaceServiceTests
    {
        [Fact]
        public async Task ShouldRetrievePlacesAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            PlaceRequest inputPlaceRequest = CreateRandomPlaceRequest();
            List<Place> randomPlaces = CreateRandomPlaces();
            List<Place> retrievedPlaces = randomPlaces;
            List<Place> expectedPlaces = retrievedPlaces.DeepClone();
            SetupCapabilities(CreatePlaceCapabilities());

            this.placeBrokerMock.Setup(broker =>
                broker.GetPlacesAsync(inputPlaceRequest, cancellationToken))
                    .ReturnsAsync(retrievedPlaces);

            // when
            List<Place> actualPlaces =
                await this.placeService.RetrievePlacesAsync(inputPlaceRequest, cancellationToken);

            // then
            actualPlaces.Should().BeEquivalentTo(expectedPlaces);
            VerifyCapabilitiesCall();

            this.placeBrokerMock.Verify(broker =>
                broker.GetPlacesAsync(inputPlaceRequest, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
