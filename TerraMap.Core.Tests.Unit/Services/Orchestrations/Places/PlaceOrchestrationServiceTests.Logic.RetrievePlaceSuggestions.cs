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
using TerraMap.Abstractions.PlaceSuggestions;
using TerraMap.Abstractions.Places;

namespace TerraMap.Core.Tests.Unit.Services.Orchestrations.Places
{
    public partial class PlaceOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldRetrievePlaceSuggestionsAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            PlaceSuggestionRequest inputPlaceSuggestionRequest = CreateRandomPlaceSuggestionRequest();
            List<PlaceSuggestion> retrievedPlaceSuggestions = CreateRandomPlaceSuggestions();
            List<PlaceSuggestion> expectedPlaceSuggestions = retrievedPlaceSuggestions.DeepClone();

            this.placeSuggestionServiceMock.Setup(service =>
                service.RetrievePlaceSuggestionsAsync(inputPlaceSuggestionRequest, cancellationToken))
                    .ReturnsAsync(retrievedPlaceSuggestions);

            // when
            List<PlaceSuggestion> actualPlaceSuggestions =
                await this.placeOrchestrationService.RetrievePlaceSuggestionsAsync(
                    inputPlaceSuggestionRequest,
                    cancellationToken);

            // then
            actualPlaceSuggestions.Should().BeEquivalentTo(expectedPlaceSuggestions);

            this.placeSuggestionServiceMock.Verify(service =>
                service.RetrievePlaceSuggestionsAsync(inputPlaceSuggestionRequest, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
