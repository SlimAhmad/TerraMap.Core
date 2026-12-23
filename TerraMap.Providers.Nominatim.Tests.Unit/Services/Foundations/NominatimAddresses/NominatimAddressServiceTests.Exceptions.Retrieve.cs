// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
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
        [Theory]
        [InlineData(HttpStatusCode.BadRequest)]
        [InlineData(HttpStatusCode.UnprocessableEntity)]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfServerRejectsAndLogItAsync(
            HttpStatusCode statusCode)
        {
            // given
            AddressRequest someAddressRequest = CreateAddressRequest();
            HttpRequestException httpRequestException = CreateHttpRequestException(statusCode);

            var rejectedNominatimAddressException =
                new RejectedNominatimAddressException(
                    message: "Nominatim address request was rejected by the server, fix the errors and try again.",
                    innerException: httpRequestException,
                    data: httpRequestException.Data);

            var expectedNominatimAddressDependencyValidationException =
                new NominatimAddressDependencyValidationException(
                    message: "Nominatim address dependency validation error occurred, fix the errors and try again.",
                    innerException: rejectedNominatimAddressException);

            this.nominatimBrokerMock.Setup(broker =>
                broker.GetPlacesAsync(
                    It.IsAny<NominatimSearch>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(httpRequestException);

            // when
            ValueTask<List<Address>> retrieveAddressesTask =
                this.nominatimAddressService.RetrieveAddressesAsync(
                    someAddressRequest,
                    TestContext.Current.CancellationToken);

            NominatimAddressDependencyValidationException actualNominatimAddressDependencyValidationException =
                await Assert.ThrowsAsync<NominatimAddressDependencyValidationException>(
                    retrieveAddressesTask.AsTask);

            // then
            actualNominatimAddressDependencyValidationException.Should().BeEquivalentTo(
                expectedNominatimAddressDependencyValidationException);

            this.nominatimBrokerMock.Verify(broker =>
                broker.GetPlacesAsync(
                    It.IsAny<NominatimSearch>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNominatimAddressDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(CriticalDependencyExceptions))]
        public async Task ShouldThrowCriticalDependencyExceptionOnRetrieveIfServerCannotBeUsedAndLogItAsync(
            Exception dependencyException)
        {
            // given
            AddressRequest someAddressRequest = CreateAddressRequest();

            var failedNominatimAddressDependencyException =
                new FailedNominatimAddressDependencyException(
                    message: "Failed Nominatim address dependency error occurred, contact support.",
                    innerException: dependencyException,
                    data: dependencyException.Data);

            var expectedNominatimAddressDependencyException =
                new NominatimAddressDependencyException(
                    message: "Nominatim address dependency error occurred, contact support.",
                    innerException: failedNominatimAddressDependencyException);

            this.nominatimBrokerMock.Setup(broker =>
                broker.GetPlacesAsync(
                    It.IsAny<NominatimSearch>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<Address>> retrieveAddressesTask =
                this.nominatimAddressService.RetrieveAddressesAsync(
                    someAddressRequest,
                    TestContext.Current.CancellationToken);

            NominatimAddressDependencyException actualNominatimAddressDependencyException =
                await Assert.ThrowsAsync<NominatimAddressDependencyException>(
                    retrieveAddressesTask.AsTask);

            // then
            actualNominatimAddressDependencyException.Should().BeEquivalentTo(
                expectedNominatimAddressDependencyException);

            this.nominatimBrokerMock.Verify(broker =>
                broker.GetPlacesAsync(
                    It.IsAny<NominatimSearch>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogCriticalAsync(It.Is(SameExceptionAs(
                    expectedNominatimAddressDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfServerFailsAndLogItAsync(
            Exception dependencyException)
        {
            // given
            AddressRequest someAddressRequest = CreateAddressRequest();

            var failedNominatimAddressDependencyException =
                new FailedNominatimAddressDependencyException(
                    message: "Failed Nominatim address dependency error occurred, contact support.",
                    innerException: dependencyException,
                    data: dependencyException.Data);

            var expectedNominatimAddressDependencyException =
                new NominatimAddressDependencyException(
                    message: "Nominatim address dependency error occurred, contact support.",
                    innerException: failedNominatimAddressDependencyException);

            this.nominatimBrokerMock.Setup(broker =>
                broker.GetPlacesAsync(
                    It.IsAny<NominatimSearch>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<Address>> retrieveAddressesTask =
                this.nominatimAddressService.RetrieveAddressesAsync(
                    someAddressRequest,
                    TestContext.Current.CancellationToken);

            NominatimAddressDependencyException actualNominatimAddressDependencyException =
                await Assert.ThrowsAsync<NominatimAddressDependencyException>(
                    retrieveAddressesTask.AsTask);

            // then
            actualNominatimAddressDependencyException.Should().BeEquivalentTo(
                expectedNominatimAddressDependencyException);

            this.nominatimBrokerMock.Verify(broker =>
                broker.GetPlacesAsync(
                    It.IsAny<NominatimSearch>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNominatimAddressDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfTimeoutOccursAndLogItAsync()
        {
            // given
            AddressRequest someAddressRequest = CreateAddressRequest();

            var operationCanceledException =
                new OperationCanceledException(new CancellationToken(canceled: true));

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutNominatimAddressException =
                new TimeoutNominatimAddressException(
                    message: "Failed Nominatim address timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedNominatimAddressDependencyException =
                new NominatimAddressDependencyException(
                    message: "Nominatim address dependency error occurred, contact support.",
                    innerException: timeoutNominatimAddressException);

            this.nominatimBrokerMock.Setup(broker =>
                broker.GetPlacesAsync(
                    It.IsAny<NominatimSearch>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<Address>> retrieveAddressesTask =
                this.nominatimAddressService.RetrieveAddressesAsync(
                    someAddressRequest,
                    TestContext.Current.CancellationToken);

            NominatimAddressDependencyException actualNominatimAddressDependencyException =
                await Assert.ThrowsAsync<NominatimAddressDependencyException>(
                    retrieveAddressesTask.AsTask);

            // then
            actualNominatimAddressDependencyException.Should().BeEquivalentTo(
                expectedNominatimAddressDependencyException);

            this.nominatimBrokerMock.Verify(broker =>
                broker.GetPlacesAsync(
                    It.IsAny<NominatimSearch>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNominatimAddressDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveAsync()
        {
            // given
            AddressRequest someAddressRequest = CreateAddressRequest();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<List<Address>> retrieveAddressesTask =
                this.nominatimAddressService.RetrieveAddressesAsync(someAddressRequest, cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveAddressesTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveIfServiceErrorOccursAndLogItAsync()
        {
            // given
            AddressRequest someAddressRequest = CreateAddressRequest();
            var serviceException = new Exception(GetRandomString());

            var failedNominatimAddressServiceException =
                new FailedNominatimAddressServiceException(
                    message: "Failed Nominatim address service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedNominatimAddressServiceException =
                new NominatimAddressServiceException(
                    message: "Nominatim address service error occurred, contact support.",
                    innerException: failedNominatimAddressServiceException);

            this.nominatimBrokerMock.Setup(broker =>
                broker.GetPlacesAsync(
                    It.IsAny<NominatimSearch>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<Address>> retrieveAddressesTask =
                this.nominatimAddressService.RetrieveAddressesAsync(
                    someAddressRequest,
                    TestContext.Current.CancellationToken);

            NominatimAddressServiceException actualNominatimAddressServiceException =
                await Assert.ThrowsAsync<NominatimAddressServiceException>(
                    retrieveAddressesTask.AsTask);

            // then
            actualNominatimAddressServiceException.Should().BeEquivalentTo(
                expectedNominatimAddressServiceException);

            this.nominatimBrokerMock.Verify(broker =>
                broker.GetPlacesAsync(
                    It.IsAny<NominatimSearch>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNominatimAddressServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
