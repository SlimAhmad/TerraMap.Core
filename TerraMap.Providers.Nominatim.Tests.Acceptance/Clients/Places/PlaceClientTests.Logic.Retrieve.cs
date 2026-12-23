// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Abstractions.Addresses;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Places;
using WireMock.RequestBuilders;

namespace TerraMap.Providers.Nominatim.Tests.Acceptance.Clients.Places
{
    public sealed partial class PlaceClientTests
    {
        private const string PlaceLayers = "poi,railway,natural,manmade";
        private const string AddressLayer = "address";

        private const string PlaceJson = """
            {
              "place_id": 1, "licence": "Data © OpenStreetMap contributors, ODbL 1.0",
              "osm_type": "way", "osm_id": 2, "lat": "43.7314", "lon": "7.4202",
              "category": "tourism", "type": "museum", "place_rank": 30, "importance": 0.5,
              "addresstype": "tourism", "name": "Palais Princier",
              "display_name": "Palais Princier, Place du Palais, Monaco",
              "address": {
                "tourism": "Palais Princier", "house_number": "1", "road": "Place du Palais",
                "city": "Monaco", "postcode": "98015", "country": "Monaco", "country_code": "mc"
              },
              "boundingbox": ["43.7311", "43.7320", "7.4190", "7.4210"]
            }
            """;

        [Fact]
        public async Task ShouldRetrievePlacesAsync()
        {
            // given
            SetupSearchResponse(PlaceLayers, CreateJsonResponse($"[{PlaceJson}]"));
            var placeRequest = new PlaceRequest();
            placeRequest.Query = "palais & musée";

            // when
            List<Place> actualPlaces = await this.terraMapClient.PlaceClient.RetrievePlacesAsync(
                placeRequest,
                TestContext.Current.CancellationToken);

            // then
            Place actualPlace = actualPlaces.Single();
            actualPlace.Name.Should().Be("Palais Princier");
            actualPlace.Category.Should().Be("museum");
            actualPlace.Coordinate.Latitude.Should().Be(43.7314);
            actualPlace.Address.City.Should().Be("Monaco");

            var requestMessage = this.wireMockServer.LogEntries.Single().RequestMessage;
            requestMessage.Headers["User-Agent"].Should().Equal(UserAgent);
            requestMessage.Query["q"].Should().Equal("palais & musée");
        }

        [Fact]
        public async Task ShouldRetrieveAddressesAsync()
        {
            // given
            SetupSearchResponse(AddressLayer, CreateJsonResponse($"[{PlaceJson}]"));
            var addressRequest = new AddressRequest();
            addressRequest.Query = "Place du Palais 1";

            var expectedAddress = new Address
            {
                Text = "Palais Princier, Place du Palais, Monaco",
                HouseNumber = "1",
                Street = "Place du Palais",
                City = "Monaco",
                PostalCode = "98015",
                Country = "Monaco",
                CountryCode = "MC",
                Coordinate = new Coordinate { Latitude = 43.7314, Longitude = 7.4202 },

                Bounds = new CoordinateBounds
                {
                    South = 43.7311,
                    West = 7.419,
                    North = 43.732,
                    East = 7.421
                }
            };

            // when
            List<Address> actualAddresses =
                await this.terraMapClient.PlaceClient.RetrieveAddressesAsync(
                    addressRequest,
                    TestContext.Current.CancellationToken);

            // then
            actualAddresses.Single().Should().BeEquivalentTo(expectedAddress);
        }

        [Fact]
        public async Task ShouldRetrieveAddressesByCoordinateAsync()
        {
            // given
            this.wireMockServer
                .Given(Request.Create()
                    .WithPath("/reverse")
                    .WithParam("lat", "43.7314")
                    .WithParam("lon", "7.4202")
                    .UsingGet())
                .RespondWith(CreateJsonResponse(PlaceJson));

            var addressRequest = new AddressRequest();
            addressRequest.Coordinate = new Coordinate { Latitude = 43.7314, Longitude = 7.4202 };

            // when
            List<Address> actualAddresses =
                await this.terraMapClient.PlaceClient.RetrieveAddressesAsync(
                    addressRequest,
                    TestContext.Current.CancellationToken);

            // then
            actualAddresses.Single().Street.Should().Be("Place du Palais");
        }

        [Fact]
        public async Task ShouldRetrieveAddressesIfNoPlaceMatchesAsync()
        {
            // given
            SetupSearchResponse(PlaceLayers, CreateJsonResponse("[]"));
            SetupSearchResponse(AddressLayer, CreateJsonResponse($"[{PlaceJson}]"));
            var placeRequest = new PlaceRequest();
            placeRequest.Query = "Place du Palais 1";

            // when
            List<Place> actualPlaces =
                await this.terraMapClient.PlaceClient.RetrievePlacesOrAddressesAsync(
                    placeRequest,
                    TestContext.Current.CancellationToken);

            // then
            actualPlaces.Single().Address.Street.Should().Be("Place du Palais");
        }
    }
}
