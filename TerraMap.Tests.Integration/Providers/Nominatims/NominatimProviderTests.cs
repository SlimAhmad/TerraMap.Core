// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Abstractions.Addresses;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Places;
using TerraMap.Providers.Nominatim;
using TerraMap.Providers.Nominatim.Models.Configurations;
using TerraMap.Tests.Integration.Brokers;

namespace TerraMap.Tests.Integration.Providers.Nominatims
{
    [Collection(nameof(MapServerCollection))]
    public class NominatimProviderTests
    {
        private readonly NominatimConfiguration nominatimConfiguration;

        public NominatimProviderTests(MapServerBroker mapServerBroker)
        {
            this.nominatimConfiguration = new NominatimConfiguration
            {
                ServerUrl = mapServerBroker.NominatimUrl,
                UserAgent = "TerraMapTests/1.0"
            };
        }

        [Fact]
        public async Task ShouldGetPlacesFromNominatimAsync()
        {
            // given
            using var nominatimPlaceProvider = new NominatimPlaceProvider(this.nominatimConfiguration);
            var placeRequest = new PlaceRequest();
            placeRequest.Query = "museum of maps";

            // when
            List<Place> actualPlaces = await nominatimPlaceProvider.GetPlacesAsync(
                placeRequest,
                TestContext.Current.CancellationToken);

            // then
            Place actualPlace = actualPlaces.Single();
            actualPlace.Name.Should().Be(OsmFileBroker.MuseumName);
            actualPlace.Category.Should().Be("museum");
            actualPlace.Address.City.Should().Be(OsmFileBroker.TownName);
            actualPlace.Address.Bounds.Should().NotBeNull();
        }

        [Fact]
        public async Task ShouldGetAddressesFromNominatimAsync()
        {
            // given
            using var nominatimAddressProvider = new NominatimAddressProvider(this.nominatimConfiguration);
            string streetName = OsmFileBroker.GetStreetName(row: 2);

            var addressRequest = new AddressRequest
            {
                Query = $"{streetName}, {OsmFileBroker.TownName}",
                CountryCodes = ["NG"]
            };

            // when
            List<Address> actualAddresses = await nominatimAddressProvider.GetAddressesAsync(
                addressRequest,
                TestContext.Current.CancellationToken);

            // then
            actualAddresses[0].Street.Should().Be(streetName);
            actualAddresses[0].CountryCode.Should().Be("NG");
            actualAddresses[0].Bounds.East.Should().BeGreaterThan(actualAddresses[0].Bounds.West);
        }

        [Fact]
        public async Task ShouldGetAddressByCoordinateFromNominatimAsync()
        {
            // given
            using var nominatimAddressProvider = new NominatimAddressProvider(this.nominatimConfiguration);
            var addressRequest = new AddressRequest();

            addressRequest.Coordinate = new Coordinate
            {
                Latitude = OsmFileBroker.GetLatitude(row: 2.1),
                Longitude = OsmFileBroker.GetLongitude(column: 3.5)
            };

            // when
            List<Address> actualAddresses = await nominatimAddressProvider.GetAddressesAsync(
                addressRequest,
                TestContext.Current.CancellationToken);

            // then
            actualAddresses.Single().HouseNumber.Should().Be(OsmFileBroker.MuseumHouseNumber);
            actualAddresses.Single().Street.Should().Be(OsmFileBroker.GetStreetName(row: 2));
        }
    }
}
