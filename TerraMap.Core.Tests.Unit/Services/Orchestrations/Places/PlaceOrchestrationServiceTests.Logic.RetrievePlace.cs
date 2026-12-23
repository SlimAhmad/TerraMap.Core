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
using TerraMap.Abstractions.Places;

namespace TerraMap.Core.Tests.Unit.Services.Orchestrations.Places
{
    public partial class PlaceOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldRetrievePlaceAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            PlaceSuggestion inputPlaceSuggestion = CreateRandomPlaceSuggestion();
            Place retrievedPlace = CreateRandomPlace();
            Place expectedPlace = retrievedPlace.DeepClone();

            this.placeSuggestionServiceMock.Setup(service =>
                service.RetrievePlaceAsync(inputPlaceSuggestion, cancellationToken))
                    .ReturnsAsync(retrievedPlace);

            // when
            Place actualPlace =
                await this.placeOrchestrationService.RetrievePlaceAsync(
                    inputPlaceSuggestion,
                    cancellationToken);

            // then
            actualPlace.Should().BeEquivalentTo(expectedPlace);

            this.placeSuggestionServiceMock.Verify(service =>
                service.RetrievePlaceAsync(inputPlaceSuggestion, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
