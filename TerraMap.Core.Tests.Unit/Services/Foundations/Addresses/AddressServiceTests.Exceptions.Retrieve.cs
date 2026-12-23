// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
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
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfProviderRejectsAndLogItAsync()
        {
            // given
            AddressRequest someAddressRequest = CreateRandomAddressRequest();
            var providerException = new FakeAddressProviderValidationException(GetRandomString());

            var rejectedAddressException =
                new RejectedAddressException(
                    message: "Address request was rejected by the provider, fix the errors and try again.",
                    innerException: providerException,
                    data: providerException.Data);

            var expectedAddressDependencyValidationException =
                new AddressDependencyValidationException(
                    message: "Address dependency validation error occurred, fix the errors and try again.",
                    innerException: rejectedAddressException);

            SetupCapabilities(CreateAddressCapabilities());

            this.addressBrokerMock.Setup(broker =>
                broker.GetAddressesAsync(someAddressRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(providerException);

            // when
            ValueTask<List<Address>> retrieveAddressesTask =
                this.addressService.RetrieveAddressesAsync(
                    someAddressRequest,
                    TestContext.Current.CancellationToken);

            AddressDependencyValidationException actualAddressDependencyValidationException =
                await Assert.ThrowsAsync<AddressDependencyValidationException>(
                    retrieveAddressesTask.AsTask);

            // then
            actualAddressDependencyValidationException.Should().BeEquivalentTo(
                expectedAddressDependencyValidationException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedAddressDependencyValidationException))),
                        Times.Once);

            this.addressBrokerMock.Verify(broker =>
                broker.GetAddressesAsync(someAddressRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(ProviderFailures))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfProviderFailsAndLogItAsync(
            Exception providerException)
        {
            // given
            AddressRequest someAddressRequest = CreateRandomAddressRequest();

            var failedAddressDependencyException =
                new FailedAddressDependencyException(
                    message: "Failed address dependency error occurred, contact support.",
                    innerException: providerException,
                    data: providerException.Data);

            var expectedAddressDependencyException =
                new AddressDependencyException(
                    message: "Address dependency error occurred, contact support.",
                    innerException: failedAddressDependencyException);

            SetupCapabilities(CreateAddressCapabilities());

            this.addressBrokerMock.Setup(broker =>
                broker.GetAddressesAsync(someAddressRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(providerException);

            // when
            ValueTask<List<Address>> retrieveAddressesTask =
                this.addressService.RetrieveAddressesAsync(
                    someAddressRequest,
                    TestContext.Current.CancellationToken);

            AddressDependencyException actualAddressDependencyException =
                await Assert.ThrowsAsync<AddressDependencyException>(
                    retrieveAddressesTask.AsTask);

            // then
            actualAddressDependencyException.Should().BeEquivalentTo(
                expectedAddressDependencyException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedAddressDependencyException))),
                        Times.Once);

            this.addressBrokerMock.Verify(broker =>
                broker.GetAddressesAsync(someAddressRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfTimeoutOccursAndLogItAsync(
            bool isInnerTokenCancelled)
        {
            // given
            AddressRequest someAddressRequest = CreateRandomAddressRequest();

            // HttpClient reports its own timeout with an inner token that is already cancelled.
            var operationCanceledException =
                new OperationCanceledException(new CancellationToken(canceled: isInnerTokenCancelled));

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutAddressException =
                new TimeoutAddressException(
                    message: "Failed address timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedAddressDependencyException =
                new AddressDependencyException(
                    message: "Address dependency error occurred, contact support.",
                    innerException: timeoutAddressException);

            SetupCapabilities(CreateAddressCapabilities());

            this.addressBrokerMock.Setup(broker =>
                broker.GetAddressesAsync(someAddressRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<Address>> retrieveAddressesTask =
                this.addressService.RetrieveAddressesAsync(
                    someAddressRequest,
                    TestContext.Current.CancellationToken);

            AddressDependencyException actualAddressDependencyException =
                await Assert.ThrowsAsync<AddressDependencyException>(
                    retrieveAddressesTask.AsTask);

            // then
            actualAddressDependencyException.Should().BeEquivalentTo(
                expectedAddressDependencyException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedAddressDependencyException))),
                        Times.Once);

            this.addressBrokerMock.Verify(broker =>
                broker.GetAddressesAsync(someAddressRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveAsync()
        {
            // given
            AddressRequest someAddressRequest = CreateRandomAddressRequest();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<List<Address>> retrieveAddressesTask =
                this.addressService.RetrieveAddressesAsync(someAddressRequest, cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveAddressesTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveIfServiceErrorOccursAndLogItAsync()
        {
            // given
            AddressRequest someAddressRequest = CreateRandomAddressRequest();
            var serviceException = new Exception(GetRandomString());

            var failedAddressServiceException =
                new FailedAddressServiceException(
                    message: "Failed address service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedAddressServiceException =
                new AddressServiceException(
                    message: "Address service error occurred, contact support.",
                    innerException: failedAddressServiceException);

            SetupCapabilities(CreateAddressCapabilities());

            this.addressBrokerMock.Setup(broker =>
                broker.GetAddressesAsync(someAddressRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<Address>> retrieveAddressesTask =
                this.addressService.RetrieveAddressesAsync(
                    someAddressRequest,
                    TestContext.Current.CancellationToken);

            AddressServiceException actualAddressServiceException =
                await Assert.ThrowsAsync<AddressServiceException>(
                    retrieveAddressesTask.AsTask);

            // then
            actualAddressServiceException.Should().BeEquivalentTo(
                expectedAddressServiceException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedAddressServiceException))),
                        Times.Once);

            this.addressBrokerMock.Verify(broker =>
                broker.GetAddressesAsync(someAddressRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
