// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.PlaceSuggestions;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.MapboxPlaceSuggestions
{
    public partial class MapboxPlaceSuggestionServiceTests
    {
        [Fact]
        public async Task ShouldRetrievePlaceSuggestionsAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;

            var inputPlaceSuggestionRequest = new PlaceSuggestionRequest
            {
                Query = "bakery",
                Center = new Coordinate { Latitude = 6.5, Longitude = 3.4 },
                Bounds = new CoordinateBounds { South = 6, West = 3, North = 7, East = 4 },
                Language = "en",
                MaximumResultCount = 8
            };

            var expectedMapboxSearch = new MapboxSearch
            {
                Query = "bakery",
                BoundingBox = "3,6,4,7",
                Proximity = "3.4,6.5",
                Language = "en",
                Limit = 8
            };

            MapboxSuggestion addressedSuggestion = CreateMapboxSuggestion(isPlace: true);
            MapboxSuggestion categorySuggestion = CreateMapboxSuggestion(isPlace: false);
            MapboxSuggestion describedSuggestion = CreateMapboxSuggestion(isPlace: true);
            describedSuggestion.FullAddress = null;
            describedSuggestion.PoiCategory = null;

            var expectedPlaceSuggestions = new List<PlaceSuggestion>
            {
                new PlaceSuggestion
                {
                    Id = addressedSuggestion.Id,
                    Name = addressedSuggestion.Name,
                    Description = addressedSuggestion.FullAddress,
                    Category = addressedSuggestion.PoiCategory[0],
                    DistanceInMeters = addressedSuggestion.Distance
                },
                new PlaceSuggestion
                {
                    Id = describedSuggestion.Id,
                    Name = describedSuggestion.Name,
                    Description = describedSuggestion.Description,
                    DistanceInMeters = describedSuggestion.Distance
                }
            };

            this.mapboxSuggestionBrokerMock.Setup(broker =>
                broker.GetSuggestionsAsync(
                    It.Is(SameMapboxSearchAs(expectedMapboxSearch)),
                    cancellationToken))
                        .ReturnsAsync([addressedSuggestion, categorySuggestion, describedSuggestion]);

            // when
            List<PlaceSuggestion> actualPlaceSuggestions =
                await this.mapboxPlaceSuggestionService.RetrievePlaceSuggestionsAsync(
                    inputPlaceSuggestionRequest,
                    cancellationToken);

            // then
            actualPlaceSuggestions.Should().BeEquivalentTo(
                expectedPlaceSuggestions,
                options => options.WithStrictOrdering());

            this.mapboxSuggestionBrokerMock.Verify(broker =>
                broker.GetSuggestionsAsync(
                    It.Is(SameMapboxSearchAs(expectedMapboxSearch)),
                    cancellationToken),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
