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
using TerraMap.Providers.Mapbox.Services.Foundations.MapboxPlaceSuggestions;
using Tynamix.ObjectFiller;

namespace TerraMap.Providers.Mapbox.Tests.Unit
{
    public class MapboxPlaceSuggestionProviderTests
    {
        private readonly Mock<IMapboxPlaceSuggestionService> mapboxPlaceSuggestionServiceMock;
        private readonly MapboxPlaceSuggestionProvider mapboxPlaceSuggestionProvider;

        public MapboxPlaceSuggestionProviderTests()
        {
            this.mapboxPlaceSuggestionServiceMock = new Mock<IMapboxPlaceSuggestionService>();

            this.mapboxPlaceSuggestionProvider =
                new MapboxPlaceSuggestionProvider(this.mapboxPlaceSuggestionServiceMock.Object);
        }

        [Fact]
        public async Task ShouldGetPlaceSuggestionsAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            PlaceSuggestionRequest inputPlaceSuggestionRequest = new Filler<PlaceSuggestionRequest>().Create();
            List<PlaceSuggestion> returnedValue = new Filler<PlaceSuggestion>().Create(count: 3).ToList();
            List<PlaceSuggestion> expectedValue = returnedValue.DeepClone();

            this.mapboxPlaceSuggestionServiceMock.Setup(service =>
                service.RetrievePlaceSuggestionsAsync(inputPlaceSuggestionRequest, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            List<PlaceSuggestion> actualValue =
                await this.mapboxPlaceSuggestionProvider.GetPlaceSuggestionsAsync(
                    inputPlaceSuggestionRequest,
                    cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.mapboxPlaceSuggestionServiceMock.Verify(service =>
                service.RetrievePlaceSuggestionsAsync(inputPlaceSuggestionRequest, cancellationToken),
                    Times.Once);

            this.mapboxPlaceSuggestionServiceMock.VerifyNoOtherCalls();
        }
    }
}