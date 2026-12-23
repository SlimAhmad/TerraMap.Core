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
using TerraMap.Abstractions.PlaceSuggestions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.PlaceSuggestions
{
    public partial class PlaceSuggestionServiceTests
    {
        [Fact]
        public async Task ShouldRetrievePlaceSuggestionsAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            PlaceSuggestionRequest inputPlaceSuggestionRequest = CreateRandomPlaceSuggestionRequest();
            List<PlaceSuggestion> randomPlaceSuggestions = CreateRandomPlaceSuggestions();
            List<PlaceSuggestion> retrievedPlaceSuggestions = randomPlaceSuggestions;
            List<PlaceSuggestion> expectedPlaceSuggestions = retrievedPlaceSuggestions.DeepClone();
            SetupCapabilities(CreatePlaceSuggestionCapabilities());

            this.placeSuggestionBrokerMock.Setup(broker =>
                broker.GetPlaceSuggestionsAsync(inputPlaceSuggestionRequest, cancellationToken))
                    .ReturnsAsync(retrievedPlaceSuggestions);

            // when
            List<PlaceSuggestion> actualPlaceSuggestions =
                await this.placeSuggestionService.RetrievePlaceSuggestionsAsync(
                    inputPlaceSuggestionRequest,
                    cancellationToken);

            // then
            actualPlaceSuggestions.Should().BeEquivalentTo(expectedPlaceSuggestions);
            VerifyCapabilitiesCall();

            this.placeSuggestionBrokerMock.Verify(broker =>
                broker.GetPlaceSuggestionsAsync(inputPlaceSuggestionRequest, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
