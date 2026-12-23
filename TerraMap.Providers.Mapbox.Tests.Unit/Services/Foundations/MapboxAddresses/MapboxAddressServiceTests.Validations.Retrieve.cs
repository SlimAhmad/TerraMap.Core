// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using KellermanSoftware.CompareNetObjects;
using Moq;
using TerraMap.Abstractions.Addresses;
using TerraMap.Abstractions.Geometries;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxAddresses.Exceptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.MapboxAddresses
{
    public partial class MapboxAddressServiceTests
    {
        public static TheoryData<AddressRequest, string, string> InvalidRequests()
        {
            var bounds = new CoordinateBounds { West = 179, East = -179 };

            return new TheoryData<AddressRequest, string, string>
            {
                {
                    new AddressRequest(),
                    nameof(AddressRequest.Query),
                    "Either a text or a coordinate is required"
                },
                {
                    new AddressRequest { Query = "Suva", Bounds = bounds },
                    nameof(AddressRequest.Bounds),
                    "Mapbox can't search an area that crosses the 180th meridian"
                }
            };
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfRequestIsNullAndLogItAsync()
        {
            // given
            AddressRequest nullAddressRequest = null;

            var nullMapboxAddressRequestException =
                new NullMapboxAddressRequestException(
                    message: "Mapbox address request is null.");

            var expectedMapboxAddressValidationException =
                new MapboxAddressValidationException(
                    message: "Mapbox address validation error occurred, fix the errors and try again.",
                    innerException: nullMapboxAddressRequestException);

            // when
            ValueTask<List<Address>> retrieveAddressesTask =
                this.mapboxAddressService.RetrieveAddressesAsync(
                    nullAddressRequest,
                    TestContext.Current.CancellationToken);

            MapboxAddressValidationException actualMapboxAddressValidationException =
                await Assert.ThrowsAsync<MapboxAddressValidationException>(
                    retrieveAddressesTask.AsTask);

            // then
            actualMapboxAddressValidationException.Should().BeEquivalentTo(
                expectedMapboxAddressValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxAddressValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(InvalidRequests))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfRequestIsInvalidAndLogItAsync(
            AddressRequest invalidAddressRequest,
            string invalidParameter,
            string expectedMessage)
        {
            // given
            var invalidMapboxAddressRequestException =
                new InvalidMapboxAddressRequestException(
                    message: "Mapbox address request is invalid, fix the errors and try again.");

            invalidMapboxAddressRequestException.AddData(
                key: invalidParameter,
                values: expectedMessage);

            var expectedMapboxAddressValidationException =
                new MapboxAddressValidationException(
                    message: "Mapbox address validation error occurred, fix the errors and try again.",
                    innerException: invalidMapboxAddressRequestException);

            // when
            ValueTask<List<Address>> retrieveAddressesTask =
                this.mapboxAddressService.RetrieveAddressesAsync(
                    invalidAddressRequest,
                    TestContext.Current.CancellationToken);

            MapboxAddressValidationException actualMapboxAddressValidationException =
                await Assert.ThrowsAsync<MapboxAddressValidationException>(
                    retrieveAddressesTask.AsTask);

            // then
            actualMapboxAddressValidationException.Should().BeEquivalentTo(
                expectedMapboxAddressValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxAddressValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
