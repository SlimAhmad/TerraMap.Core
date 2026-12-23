// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Addresses;
using TerraMap.Abstractions.Geometries;
using TerraMap.Providers.Nominatim.Models.Brokers.Nominatims;

namespace TerraMap.Providers.Nominatim.Tests.Unit.Services.Foundations.NominatimAddresses
{
    public partial class NominatimAddressServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveAddressesAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            NominatimPlace nominatimPlace = CreateNominatimPlace(CreateNominatimAddress());
            NominatimPlace barePlace = CreateNominatimPlace(nominatimAddress: null);
            barePlace.BoundingBox = null;

            var inputAddressRequest = new AddressRequest
            {
                Query = GetRandomString(),
                Bounds = new CoordinateBounds { South = 6.25, West = -3.5, North = 6.75, East = 3.0000001 },
                CountryCodes = ["NG", "GH"],
                Language = "en",
                MaximumResultCount = 7
            };

            var expectedNominatimSearch = new NominatimSearch
            {
                Query = inputAddressRequest.Query,
                Layer = "address",
                ViewBox = "-3.5,6.25,3.0000001,6.75",
                IsBounded = true,
                CountryCodes = "ng,gh",
                Language = "en",
                Limit = 7
            };

            var expectedBareAddress = new Address
            {
                Text = barePlace.DisplayName,
                Coordinate = new Coordinate { Latitude = 6.5, Longitude = 3.4 }
            };

            this.nominatimBrokerMock.Setup(broker =>
                broker.GetPlacesAsync(
                    It.Is(SameNominatimSearchAs(expectedNominatimSearch)),
                    cancellationToken))
                        .ReturnsAsync([nominatimPlace, barePlace]);

            // when
            List<Address> actualAddresses =
                await this.nominatimAddressService.RetrieveAddressesAsync(
                    inputAddressRequest,
                    cancellationToken);

            // then
            actualAddresses.Should().BeEquivalentTo(
                [CreateExpectedAddress(nominatimPlace), expectedBareAddress]);

            this.nominatimBrokerMock.Verify(broker =>
                broker.GetPlacesAsync(
                    It.Is(SameNominatimSearchAs(expectedNominatimSearch)),
                    cancellationToken),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(nameof(NominatimAddress.Town))]
        [InlineData(nameof(NominatimAddress.Village))]
        [InlineData(nameof(NominatimAddress.Municipality))]
        [InlineData(nameof(NominatimAddress.Hamlet))]
        public async Task ShouldRetrieveAddressWithSmallSettlementAsCityAsync(string propertyName)
        {
            // given
            AddressRequest someAddressRequest = CreateAddressRequest();
            var nominatimAddress = new NominatimAddress();
            typeof(NominatimAddress).GetProperty(propertyName).SetValue(nominatimAddress, "Epe");

            this.nominatimBrokerMock.Setup(broker =>
                broker.GetPlacesAsync(It.IsAny<NominatimSearch>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync([CreateNominatimPlace(nominatimAddress)]);

            // when
            List<Address> actualAddresses =
                await this.nominatimAddressService.RetrieveAddressesAsync(
                    someAddressRequest,
                    TestContext.Current.CancellationToken);

            // then
            actualAddresses.Should().ContainSingle().Which.City.Should().Be("Epe");
        }

        [Fact]
        public async Task ShouldRetrieveAddressByCoordinateAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            NominatimPlace nominatimPlace = CreateNominatimPlace(CreateNominatimAddress());

            var inputAddressRequest = new AddressRequest
            {
                Coordinate = new Coordinate { Latitude = 6.45, Longitude = 3.39 },
                Language = "yo"
            };

            this.nominatimBrokerMock.Setup(broker =>
                broker.GetPlaceByCoordinateAsync(6.45, 3.39, "yo", cancellationToken))
                    .ReturnsAsync(nominatimPlace);

            // when
            List<Address> actualAddresses =
                await this.nominatimAddressService.RetrieveAddressesAsync(
                    inputAddressRequest,
                    cancellationToken);

            // then
            actualAddresses.Should().BeEquivalentTo([CreateExpectedAddress(nominatimPlace)]);

            this.nominatimBrokerMock.Verify(broker =>
                broker.GetPlaceByCoordinateAsync(6.45, 3.39, "yo", cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveNoAddressesIfNothingIsAtCoordinateAsync()
        {
            // given
            var someAddressRequest = new AddressRequest();
            someAddressRequest.Coordinate = new Coordinate();
            var nominatimPlace = new NominatimPlace();
            nominatimPlace.Error = "Unable to geocode";

            this.nominatimBrokerMock.Setup(broker =>
                broker.GetPlaceByCoordinateAsync(
                    It.IsAny<double>(),
                    It.IsAny<double>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                        .ReturnsAsync(nominatimPlace);

            // when
            List<Address> actualAddresses =
                await this.nominatimAddressService.RetrieveAddressesAsync(
                    someAddressRequest,
                    TestContext.Current.CancellationToken);

            // then
            actualAddresses.Should().BeEmpty();
        }
    }
}
