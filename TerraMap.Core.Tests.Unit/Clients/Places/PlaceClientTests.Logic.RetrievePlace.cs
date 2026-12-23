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
using Tynamix.ObjectFiller;

namespace TerraMap.Core.Tests.Unit.Clients.Places
{
    public partial class PlaceClientTests
    {
        [Fact]
        public async Task ShouldRetrievePlaceAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            PlaceSuggestion inputPlaceSuggestion = new Filler<PlaceSuggestion>().Create();
            Place returnedValue = new Filler<Place>().Create();
            Place expectedValue = returnedValue.DeepClone();

            this.placeOrchestrationServiceMock.Setup(service =>
                service.RetrievePlaceAsync(inputPlaceSuggestion, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            Place actualValue =
                await this.placeClient.RetrievePlaceAsync(inputPlaceSuggestion, cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.placeOrchestrationServiceMock.Verify(service =>
                service.RetrievePlaceAsync(inputPlaceSuggestion, cancellationToken),
                    Times.Once);

            this.placeOrchestrationServiceMock.VerifyNoOtherCalls();
        }
    }
}
