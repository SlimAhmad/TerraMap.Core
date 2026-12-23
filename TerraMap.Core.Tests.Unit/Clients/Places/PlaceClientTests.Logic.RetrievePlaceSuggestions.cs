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
using Tynamix.ObjectFiller;

namespace TerraMap.Core.Tests.Unit.Clients.Places
{
    public partial class PlaceClientTests
    {
        [Fact]
        public async Task ShouldRetrievePlaceSuggestionsAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            PlaceSuggestionRequest inputPlaceSuggestionRequest = new Filler<PlaceSuggestionRequest>().Create();
            List<PlaceSuggestion> returnedValue = new Filler<PlaceSuggestion>().Create(count: 3).ToList();
            List<PlaceSuggestion> expectedValue = returnedValue.DeepClone();

            this.placeOrchestrationServiceMock.Setup(service =>
                service.RetrievePlaceSuggestionsAsync(inputPlaceSuggestionRequest, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            List<PlaceSuggestion> actualValue =
                await this.placeClient.RetrievePlaceSuggestionsAsync(inputPlaceSuggestionRequest, cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.placeOrchestrationServiceMock.Verify(service =>
                service.RetrievePlaceSuggestionsAsync(inputPlaceSuggestionRequest, cancellationToken),
                    Times.Once);

            this.placeOrchestrationServiceMock.VerifyNoOtherCalls();
        }
    }
}
