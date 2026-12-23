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
    }
}
