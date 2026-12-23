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
using TerraMap.Core.Models.Services.Foundations.Addresses.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.Addresses
{
    public partial class AddressServiceTests
    {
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
    }
}
