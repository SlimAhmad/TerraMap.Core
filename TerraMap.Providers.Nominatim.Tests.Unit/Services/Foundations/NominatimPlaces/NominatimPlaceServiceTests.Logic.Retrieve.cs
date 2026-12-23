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
using TerraMap.Providers.Nominatim.Models.Brokers.Nominatims;

namespace TerraMap.Providers.Nominatim.Tests.Unit.Services.Foundations.NominatimPlaces
{
    public partial class NominatimPlaceServiceTests
    {
        public static TheoryData<Coordinate, CoordinateBounds, string, bool> Areas()
        {
            var bounds = new CoordinateBounds { South = 6.25, West = -3.5, North = 6.75, East = 3.0000001 };
            var center = new Coordinate { Latitude = 6.5, Longitude = 3.5 };
            var corner = new Coordinate { Latitude = -90, Longitude = 180 };

            return new TheoryData<Coordinate, CoordinateBounds, string, bool>
            {
                { null, null, null, false },
                { center, null, "3.25,6.25,3.75,6.75", false },
                { corner, null, "179.75,-90,180,-89.75", false },
                { null, bounds, "-3.5,6.25,3.0000001,6.75", true },
                { center, bounds, "-3.5,6.25,3.0000001,6.75", true }
            };
        }

        [Theory]
        [MemberData(nameof(Areas))]
        public async Task ShouldRetrievePlacesAsync(
            Coordinate center,
            CoordinateBounds bounds,
            string expectedViewBox,
            bool isBounded)
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            NominatimPlace nominatimPlace = CreateNominatimPlace(CreateNominatimAddress());
            NominatimPlace unnamedPlace = CreateNominatimPlace(CreateNominatimAddress());
            unnamedPlace.Name = "";

            var inputPlaceRequest = new PlaceRequest
            {
                Query = GetRandomString(),
                Center = center,
                Bounds = bounds,
                Language = "en",
                MaximumResultCount = 7
            };

            var expectedNominatimSearch = new NominatimSearch
            {
                Query = inputPlaceRequest.Query,
                Layer = "poi,railway,natural,manmade",
                ViewBox = expectedViewBox,
                IsBounded = isBounded,
                Language = "en",
                Limit = 7
            };

            var expectedPlace = new Place
            {
                Name = nominatimPlace.Name,
                Category = "hospital",
                Coordinate = new Coordinate { Latitude = 6.5, Longitude = 3.4 },
                Address = CreateExpectedAddress(nominatimPlace)
            };

            var expectedUnnamedPlace = new Place
            {
                Category = "hospital",
                Coordinate = new Coordinate { Latitude = 6.5, Longitude = 3.4 },
                Address = CreateExpectedAddress(unnamedPlace)
            };

            this.nominatimBrokerMock.Setup(broker =>
                broker.GetPlacesAsync(
                    It.Is(SameNominatimSearchAs(expectedNominatimSearch)),
                    cancellationToken))
                        .ReturnsAsync([nominatimPlace, unnamedPlace]);

            // when
            List<Place> actualPlaces =
                await this.nominatimPlaceService.RetrievePlacesAsync(
                    inputPlaceRequest,
                    cancellationToken);

            // then
            actualPlaces.Should().BeEquivalentTo([expectedPlace, expectedUnnamedPlace]);

            this.nominatimBrokerMock.Verify(broker =>
                broker.GetPlacesAsync(
                    It.Is(SameNominatimSearchAs(expectedNominatimSearch)),
                    cancellationToken),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
