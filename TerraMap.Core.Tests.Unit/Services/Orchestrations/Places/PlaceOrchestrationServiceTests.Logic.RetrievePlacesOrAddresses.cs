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
using TerraMap.Abstractions.Addresses;
using TerraMap.Abstractions.Places;

namespace TerraMap.Core.Tests.Unit.Services.Orchestrations.Places
{
    public partial class PlaceOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldRetrievePlacesOrAddressesIfPlacesExistAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            PlaceRequest inputPlaceRequest = CreateRandomPlaceRequest();
            List<Place> retrievedPlaces = CreateRandomPlaces();
            List<Place> expectedPlaces = retrievedPlaces.DeepClone();

            this.placeServiceMock.Setup(service =>
                service.RetrievePlacesAsync(inputPlaceRequest, cancellationToken))
                    .ReturnsAsync(retrievedPlaces);

            // when
            List<Place> actualPlaces =
                await this.placeOrchestrationService.RetrievePlacesOrAddressesAsync(
                    inputPlaceRequest,
                    cancellationToken);

            // then
            actualPlaces.Should().BeEquivalentTo(expectedPlaces);

            this.placeServiceMock.Verify(service =>
                service.RetrievePlacesAsync(inputPlaceRequest, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrievePlacesOrAddressesIfNoPlaceExistsAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            PlaceRequest inputPlaceRequest = CreateRandomPlaceRequest();
            List<Address> retrievedAddresses = CreateRandomAddresses();

            var expectedAddressRequest = new AddressRequest
            {
                Query = inputPlaceRequest.Query,
                Bounds = inputPlaceRequest.Bounds,
                Language = inputPlaceRequest.Language,
                MaximumResultCount = inputPlaceRequest.MaximumResultCount
            };

            List<Place> expectedPlaces = retrievedAddresses.Select(address =>
                new Place { Name = address.Text, Coordinate = address.Coordinate, Address = address })
                    .ToList();

            this.placeServiceMock.Setup(service =>
                service.RetrievePlacesAsync(inputPlaceRequest, cancellationToken))
                    .ReturnsAsync([]);

            this.addressServiceMock.Setup(service =>
                service.RetrieveAddressesAsync(
                    It.Is(SameAddressRequestAs(expectedAddressRequest)),
                    cancellationToken))
                        .ReturnsAsync(retrievedAddresses);

            // when
            List<Place> actualPlaces =
                await this.placeOrchestrationService.RetrievePlacesOrAddressesAsync(
                    inputPlaceRequest,
                    cancellationToken);

            // then
            actualPlaces.Should().BeEquivalentTo(expectedPlaces);

            this.placeServiceMock.Verify(service =>
                service.RetrievePlacesAsync(inputPlaceRequest, cancellationToken),
                    Times.Once);

            this.addressServiceMock.Verify(service =>
                service.RetrieveAddressesAsync(
                    It.Is(SameAddressRequestAs(expectedAddressRequest)),
                    cancellationToken),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
