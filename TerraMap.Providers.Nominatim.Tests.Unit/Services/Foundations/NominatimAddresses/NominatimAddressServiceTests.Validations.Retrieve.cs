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
using TerraMap.Providers.Nominatim.Models.Brokers.Nominatims;
using TerraMap.Providers.Nominatim.Models.Services.Foundations.NominatimAddresses.Exceptions;

namespace TerraMap.Providers.Nominatim.Tests.Unit.Services.Foundations.NominatimAddresses
{
    public partial class NominatimAddressServiceTests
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
                    "Nominatim can't search an area that crosses the 180th meridian"
                }
            };
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfRequestIsNullAndLogItAsync()
        {
            // given
            AddressRequest nullAddressRequest = null;

            var nullNominatimAddressRequestException =
                new NullNominatimAddressRequestException(
                    message: "Nominatim address request is null.");

            var expectedNominatimAddressValidationException =
                new NominatimAddressValidationException(
                    message: "Nominatim address validation error occurred, fix the errors and try again.",
                    innerException: nullNominatimAddressRequestException);

            // when
            ValueTask<List<Address>> retrieveAddressesTask =
                this.nominatimAddressService.RetrieveAddressesAsync(
                    nullAddressRequest,
                    TestContext.Current.CancellationToken);

            NominatimAddressValidationException actualNominatimAddressValidationException =
                await Assert.ThrowsAsync<NominatimAddressValidationException>(
                    retrieveAddressesTask.AsTask);

            // then
            actualNominatimAddressValidationException.Should().BeEquivalentTo(
                expectedNominatimAddressValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNominatimAddressValidationException))),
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
            var invalidNominatimAddressRequestException =
                new InvalidNominatimAddressRequestException(
                    message: "Nominatim address request is invalid, fix the errors and try again.");

            invalidNominatimAddressRequestException.AddData(
                key: invalidParameter,
                values: expectedMessage);

            var expectedNominatimAddressValidationException =
                new NominatimAddressValidationException(
                    message: "Nominatim address validation error occurred, fix the errors and try again.",
                    innerException: invalidNominatimAddressRequestException);

            // when
            ValueTask<List<Address>> retrieveAddressesTask =
                this.nominatimAddressService.RetrieveAddressesAsync(
                    invalidAddressRequest,
                    TestContext.Current.CancellationToken);

            NominatimAddressValidationException actualNominatimAddressValidationException =
                await Assert.ThrowsAsync<NominatimAddressValidationException>(
                    retrieveAddressesTask.AsTask);

            // then
            actualNominatimAddressValidationException.Should().BeEquivalentTo(
                expectedNominatimAddressValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNominatimAddressValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
