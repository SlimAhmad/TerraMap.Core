// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Addresses;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Places;
using TerraMap.Abstractions.PlaceSuggestions;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.MapboxPlaceSuggestions
{
    public partial class MapboxPlaceSuggestionServiceTests
    {
        [Fact]
        public async Task ShouldRetrievePlaceAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            PlaceSuggestion inputPlaceSuggestion = CreatePlaceSuggestion();
            MapboxFeatureResponse mapboxFeatureResponse = CreateMapboxFeatureResponse();
            MapboxFeatureProperties properties = mapboxFeatureResponse.Features[0].Properties;

            var expectedPlace = new Place
            {
                Name = properties.Name,
                Category = "bakery",
                Coordinate = new Coordinate { Latitude = 6.5, Longitude = 3.4 },

                Address = new Address
                {
                    Text = properties.FullAddress,
                    City = "Lagos",
                    CountryCode = "NG",
                    Coordinate = new Coordinate { Latitude = 6.5, Longitude = 3.4 }
                }
            };

            this.mapboxSuggestionBrokerMock.Setup(broker =>
                broker.GetFeaturesBySuggestionIdAsync(inputPlaceSuggestion.Id, cancellationToken))
                    .ReturnsAsync(mapboxFeatureResponse);

            // when
            Place actualPlace =
                await this.mapboxPlaceSuggestionService.RetrievePlaceAsync(
                    inputPlaceSuggestion,
                    cancellationToken);

            // then
            actualPlace.Should().BeEquivalentTo(expectedPlace);

            this.mapboxSuggestionBrokerMock.Verify(broker =>
                broker.GetFeaturesBySuggestionIdAsync(inputPlaceSuggestion.Id, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        private static MapboxFeatureResponse CreateMapboxFeatureResponse()
        {
            var mapboxFeature = new MapboxFeature();

            mapboxFeature.Properties = new MapboxFeatureProperties
            {
                Name = GetRandomString(),
                FullAddress = GetRandomString(),
                PoiCategory = ["bakery", "shop"],
                Coordinates = new MapboxPosition { Longitude = 3.4, Latitude = 6.5 },

                Context = new MapboxFeatureContext
                {
                    Place = new MapboxContextPart { Name = "Lagos" },
                    Country = new MapboxContextPart { CountryCode = "ng" }
                }
            };

            var mapboxFeatureResponse = new MapboxFeatureResponse();
            mapboxFeatureResponse.Features = [mapboxFeature];

            return mapboxFeatureResponse;
        }
    }
}
