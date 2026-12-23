// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.Places;
using TerraMap.Abstractions.PlaceSuggestions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.PlaceSuggestions
{
    public partial class PlaceSuggestionServiceTests
    {
        [Fact]
        public async Task ShouldRetrievePlaceAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            PlaceSuggestion inputPlaceSuggestion = CreateRandomPlaceSuggestion();
            Place retrievedPlace = CreateRandomPlace();
            Place expectedPlace = retrievedPlace.DeepClone();
            SetupCapabilities(CreatePlaceSuggestionCapabilities());

            this.placeSuggestionBrokerMock.Setup(broker =>
                broker.GetPlaceAsync(inputPlaceSuggestion, cancellationToken))
                    .ReturnsAsync(retrievedPlace);

            // when
            Place actualPlace =
                await this.placeSuggestionService.RetrievePlaceAsync(inputPlaceSuggestion, cancellationToken);

            // then
            actualPlace.Should().BeEquivalentTo(expectedPlace);
            VerifyCapabilitiesCall();

            this.placeSuggestionBrokerMock.Verify(broker =>
                broker.GetPlaceAsync(inputPlaceSuggestion, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
