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
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.MapboxAddresses
{
    public partial class MapboxAddressServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveAddressesAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            MapboxFeature mapboxFeature = CreateMapboxFeature(CreateMapboxFeatureContext());
            MapboxFeature bareFeature = CreateMapboxFeature(mapboxFeatureContext: null);
            bareFeature.Properties.FullAddress = null;
            bareFeature.Properties.Bbox = null;

            var inputAddressRequest = new AddressRequest
            {
                Query = GetRandomString(),
                Bounds = new CoordinateBounds { South = 6.25, West = -3.5, North = 6.75, East = 3.0000001 },
                CountryCodes = ["NG", "GH"],
                Language = "en",
                MaximumResultCount = 7
            };

            var expectedMapboxSearch = new MapboxSearch
            {
                Query = inputAddressRequest.Query,
                BoundingBox = "-3.5,6.25,3.0000001,6.75",
                CountryCodes = "ng,gh",
                Language = "en",
                Limit = 7
            };

            var expectedBareAddress = new Address
            {
                Text = bareFeature.Properties.Name,
                Coordinate = new Coordinate { Latitude = 6.5, Longitude = 3.4 }
            };

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetAddressesAsync(
                    It.Is(SameMapboxSearchAs(expectedMapboxSearch)),
                    cancellationToken))
                        .ReturnsAsync(CreateMapboxFeatureResponse(mapboxFeature, bareFeature));

            // when
            List<Address> actualAddresses =
                await this.mapboxAddressService.RetrieveAddressesAsync(
                    inputAddressRequest,
                    cancellationToken);

            // then
            actualAddresses.Should().BeEquivalentTo(
                [CreateExpectedAddress(mapboxFeature), expectedBareAddress]);

            this.mapboxBrokerMock.Verify(broker =>
                broker.GetAddressesAsync(
                    It.Is(SameMapboxSearchAs(expectedMapboxSearch)),
                    cancellationToken),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveAddressesByCoordinateAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            MapboxFeature mapboxFeature = CreateMapboxFeature(CreateMapboxFeatureContext());
            MapboxFeature widerFeature = CreateMapboxFeature(CreateMapboxFeatureContext());

            var inputAddressRequest = new AddressRequest
            {
                Coordinate = new Coordinate { Latitude = 6.45, Longitude = 3.39 },
                Language = "yo",
                MaximumResultCount = 1
            };

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetAddressesByCoordinateAsync(6.45, 3.39, "yo", cancellationToken))
                    .ReturnsAsync(CreateMapboxFeatureResponse(mapboxFeature, widerFeature));

            // when
            List<Address> actualAddresses =
                await this.mapboxAddressService.RetrieveAddressesAsync(
                    inputAddressRequest,
                    cancellationToken);

            // then
            actualAddresses.Should().BeEquivalentTo([CreateExpectedAddress(mapboxFeature)]);

            this.mapboxBrokerMock.Verify(broker =>
                broker.GetAddressesByCoordinateAsync(6.45, 3.39, "yo", cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
