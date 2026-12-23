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
using TerraMap.Abstractions.Places;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.MapboxPlaces
{
    public partial class MapboxPlaceServiceTests
    {
        [Fact]
        public async Task ShouldRetrievePlacesAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            MapboxFeature mapboxFeature = CreateMapboxFeature(CreateMapboxFeatureContext());
            mapboxFeature.Properties.PoiCategory = ["hospital", "health"];

            var inputPlaceRequest = new PlaceRequest
            {
                Query = GetRandomString(),
                Center = new Coordinate { Latitude = 6.5, Longitude = -0.0000001 },
                Bounds = new CoordinateBounds { South = 6.25, West = -3.5, North = 6.75, East = 3.0000001 },
                Language = "en",
                MaximumResultCount = 7
            };

            var expectedMapboxSearch = new MapboxSearch
            {
                Query = inputPlaceRequest.Query,
                BoundingBox = "-3.5,6.25,3.0000001,6.75",
                Proximity = "-0.0000001,6.5",
                Language = "en",
                Limit = 7
            };

            var expectedPlace = new Place
            {
                Name = mapboxFeature.Properties.Name,
                Category = "hospital",
                Coordinate = new Coordinate { Latitude = 6.5, Longitude = 3.4 },
                Address = CreateExpectedAddress(mapboxFeature)
            };

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetPlacesAsync(
                    It.Is(SameMapboxSearchAs(expectedMapboxSearch)),
                    cancellationToken))
                        .ReturnsAsync(CreateMapboxFeatureResponse(mapboxFeature));

            // when
            List<Place> actualPlaces =
                await this.mapboxPlaceService.RetrievePlacesAsync(inputPlaceRequest, cancellationToken);

            // then
            actualPlaces.Should().BeEquivalentTo([expectedPlace]);

            this.mapboxBrokerMock.Verify(broker =>
                broker.GetPlacesAsync(
                    It.Is(SameMapboxSearchAs(expectedMapboxSearch)),
                    cancellationToken),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
