// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Abstractions.Addresses;
using TerraMap.Abstractions.Geometries;

namespace TerraMap.Providers.Mapbox.Tests.Acceptance.Clients.Addresses
{
    public sealed partial class AddressClientTests
    {
        [Fact]
        public async Task ShouldRetrieveAddressesAsync()
        {
            // given
            string json = """
                {
                  "type": "FeatureCollection", "attribution": "Some credit",
                  "features": [
                    {
                      "type": "Feature", "geometry": { "type": "Point", "coordinates": [7.4202, 43.7314] },
                      "properties": {
                        "mapbox_id": "some-id", "name": "1 Place du Palais",
                        "full_address": "1 Place du Palais, 98015 Monaco, Monaco",
                        "coordinates": { "longitude": 7.4202, "latitude": 43.7314 },
                        "bbox": [7.419, 43.7311, 7.421, 43.732],
                        "context": {
                          "address": {
                            "name": "1 Place du Palais", "address_number": "1", "street_name": "Place du Palais"
                          },
                          "postcode": { "name": "98015" }, "place": { "name": "Monaco" },
                          "country": { "name": "Monaco", "country_code": "MC", "country_code_alpha_3": "MCO" }
                        }
                      }
                    }
                  ]
                }
                """;

            SetupResponse(HttpStatusCode.OK, json);

            // when
            List<Address> actualResult = await this.terraMapClient.PlaceClient.RetrieveAddressesAsync(
                CreateAddressRequest(),
                TestContext.Current.CancellationToken);

            // then
            var expectedAddress = new Address
            {
                Text = "1 Place du Palais, 98015 Monaco, Monaco",
                HouseNumber = "1",
                Street = "Place du Palais",
                City = "Monaco",
                PostalCode = "98015",
                Country = "Monaco",
                CountryCode = "MC",
                Coordinate = new Coordinate { Latitude = 43.7314, Longitude = 7.4202 },
                Bounds = new CoordinateBounds { South = 43.7311, West = 7.419, North = 43.732, East = 7.421 }
            };

            actualResult.Should().BeEquivalentTo([expectedAddress]);
        }

        [Fact]
        public async Task ShouldRetrieveNoAddressesIfMapboxFindsNoneAsync()
        {
            // given
            SetupResponse(HttpStatusCode.OK, json: "{ \"features\": [] }");

            // when
            List<Address> actualResult = await this.terraMapClient.PlaceClient.RetrieveAddressesAsync(
                CreateAddressRequest(),
                TestContext.Current.CancellationToken);

            // then
            actualResult.Should().BeEmpty();
        }
    }
}
