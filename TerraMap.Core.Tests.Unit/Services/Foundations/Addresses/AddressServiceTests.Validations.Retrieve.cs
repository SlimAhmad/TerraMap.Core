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
using TerraMap.Core.Models.Services.Foundations.Addresses.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.Addresses
{
    public partial class AddressServiceTests
    {
        public static TheoryData<AddressRequest, string, string> InvalidAddressRequests()
        {
            const string oneMessage = "Either a text or a coordinate is required";
            const string countryMessage = "Two-letter country codes are required";

            const string worldMessage =
                "Latitude must be between -90 and 90, and longitude between -180 and 180";

            const string boundsMessage =
                "Latitudes must be between -90 and 90 with south below north, " +
                    "and longitudes between -180 and 180";

            var somewhere = new Coordinate { Latitude = 6.5, Longitude = 3.4 };

            var invalidAddressRequests = new TheoryData<AddressRequest, string, string>
            {
                { new AddressRequest(), nameof(AddressRequest.Query), oneMessage },
                { new AddressRequest { Query = " " }, nameof(AddressRequest.Query), oneMessage },
                {
                    new AddressRequest { Query = "Marina", Coordinate = somewhere },
                    nameof(AddressRequest.Query),
                    oneMessage
                },
                {
                    new AddressRequest { Query = "Marina", MaximumResultCount = 0 },
                    nameof(AddressRequest.MaximumResultCount),
                    "Value must be at least 1"
                }
            };

            foreach (string countryCode in new[] { null, "", "N", "NGA", "N1" })
            {
                invalidAddressRequests.Add(
                    new AddressRequest { Query = "Marina", CountryCodes = ["NG", countryCode] },
                    nameof(AddressRequest.CountryCodes),
                    countryMessage);
            }

            foreach ((double latitude, double longitude) in new[]
            {
                (-90.1, 0.0), (90.1, 0.0), (double.NaN, 0.0), (0.0, -180.1), (0.0, 180.1), (0.0, double.NaN)
            })
            {
                var coordinate = new Coordinate { Latitude = latitude, Longitude = longitude };

                invalidAddressRequests.Add(
                    new AddressRequest { Coordinate = coordinate },
                    nameof(AddressRequest.Coordinate),
                    worldMessage);
            }

            foreach (CoordinateBounds bounds in new[]
            {
                CreateBounds(south: -90.1, west: 0, north: 0, east: 0),
                CreateBounds(south: 0, west: -180.1, north: 0, east: 0),
                CreateBounds(south: 0, west: 0, north: 90.1, east: 0),
                CreateBounds(south: 0, west: 0, north: 0, east: 180.1),
                CreateBounds(south: 1, west: 0, north: 0, east: 0),
                CreateBounds(south: double.NaN, west: 0, north: 0, east: 0)
            })
            {
                invalidAddressRequests.Add(
                    new AddressRequest { Query = "Marina", Bounds = bounds },
                    nameof(AddressRequest.Bounds),
                    boundsMessage);
            }

            return invalidAddressRequests;
        }

        public static TheoryData<AddressRequest, AddressCapabilities, string> UnsupportedAddressRequests()
        {
            AddressRequest addressRequest = CreateRandomAddressRequest();
            var coordinateAddressRequest = new AddressRequest();
            coordinateAddressRequest.Coordinate = new Coordinate { Latitude = 6.5, Longitude = 3.4 };
            AddressRequest boundsAddressRequest = CreateRandomAddressRequest();
            boundsAddressRequest.Bounds = CreateBounds(south: 6, west: 3, north: 7, east: 4);
            AddressRequest countryAddressRequest = CreateRandomAddressRequest();
            countryAddressRequest.CountryCodes = ["NG"];
            AddressRequest largeAddressRequest = CreateRandomAddressRequest();
            largeAddressRequest.MaximumResultCount = 41;

            return new TheoryData<AddressRequest, AddressCapabilities, string>
            {
                {
                    addressRequest,
                    null,
                    "Addresses are not supported, no address provider is registered."
                },
                {
                    coordinateAddressRequest,
                    CreateAddressCapabilities(),
                    "Addresses at a coordinate are not supported by the provider."
                },
                {
                    boundsAddressRequest,
                    CreateAddressCapabilities(),
                    "Addresses in an area are not supported by the provider."
                },
                {
                    countryAddressRequest,
                    CreateAddressCapabilities(),
                    "Addresses in chosen countries are not supported by the provider."
                },
                {
                    largeAddressRequest,
                    CreateAddressCapabilities(),
                    "41 results are not supported, the provider supports up to 40."
                }
            };
        }

        private static CoordinateBounds CreateBounds(double south, double west, double north, double east)
        {
            return new CoordinateBounds
            {
                South = south,
                West = west,
                North = north,
                East = east
            };
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfAddressRequestIsNullAndLogItAsync()
        {
            // given
            AddressRequest nullAddressRequest = null;

            var nullAddressRequestException =
                new NullAddressRequestException(
                    message: "Address request is null.");

            var expectedAddressValidationException =
                new AddressValidationException(
                    message: "Address validation error occurred, fix the errors and try again.",
                    innerException: nullAddressRequestException);

            // when
            ValueTask<List<Address>> retrieveAddressesTask =
                this.addressService.RetrieveAddressesAsync(
                    nullAddressRequest,
                    TestContext.Current.CancellationToken);

            AddressValidationException actualAddressValidationException =
                await Assert.ThrowsAsync<AddressValidationException>(
                    retrieveAddressesTask.AsTask);

            // then
            actualAddressValidationException.Should().BeEquivalentTo(
                expectedAddressValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedAddressValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(InvalidAddressRequests))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfAddressRequestIsInvalidAndLogItAsync(
            AddressRequest invalidAddressRequest,
            string invalidParameter,
            string expectedMessage)
        {
            // given
            var invalidAddressRequestException =
                new InvalidAddressRequestException(
                    message: "Address request is invalid, fix the errors and try again.");

            invalidAddressRequestException.AddData(
                key: invalidParameter,
                values: expectedMessage);

            var expectedAddressValidationException =
                new AddressValidationException(
                    message: "Address validation error occurred, fix the errors and try again.",
                    innerException: invalidAddressRequestException);

            // when
            ValueTask<List<Address>> retrieveAddressesTask =
                this.addressService.RetrieveAddressesAsync(
                    invalidAddressRequest,
                    TestContext.Current.CancellationToken);

            AddressValidationException actualAddressValidationException =
                await Assert.ThrowsAsync<AddressValidationException>(
                    retrieveAddressesTask.AsTask);

            // then
            actualAddressValidationException.Should().BeEquivalentTo(
                expectedAddressValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedAddressValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(UnsupportedAddressRequests))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfAddressRequestIsNotSupportedAndLogItAsync(
            AddressRequest unsupportedAddressRequest,
            AddressCapabilities addressCapabilities,
            string expectedMessage)
        {
            // given
            var notSupportedAddressException =
                new NotSupportedAddressException(
                    message: expectedMessage);

            var expectedAddressValidationException =
                new AddressValidationException(
                    message: "Address validation error occurred, fix the errors and try again.",
                    innerException: notSupportedAddressException);

            SetupCapabilities(addressCapabilities);

            // when
            ValueTask<List<Address>> retrieveAddressesTask =
                this.addressService.RetrieveAddressesAsync(
                    unsupportedAddressRequest,
                    TestContext.Current.CancellationToken);

            AddressValidationException actualAddressValidationException =
                await Assert.ThrowsAsync<AddressValidationException>(
                    retrieveAddressesTask.AsTask);

            // then
            actualAddressValidationException.Should().BeEquivalentTo(
                expectedAddressValidationException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedAddressValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
