// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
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
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfServerRejectsAndLogItAsync()
        {
            // given
            AddressRequest someAddressRequest = CreateAddressRequest();

            var mapboxFeatureResponse = new MapboxFeatureResponse();
            mapboxFeatureResponse.Message = GetRandomString();

            var rejectedMapboxAddressException =
                new RejectedMapboxAddressException(
                    message: "Mapbox address request was rejected by the server: " +
                        mapboxFeatureResponse.Message);

            var expectedMapboxAddressDependencyValidationException =
                new MapboxAddressDependencyValidationException(
                    message: "Mapbox address dependency validation error occurred, fix the errors and try again.",
                    innerException: rejectedMapboxAddressException);

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetAddressesAsync(
                    It.IsAny<MapboxSearch>(),
                    It.IsAny<CancellationToken>()))
                    .ReturnsAsync(mapboxFeatureResponse);

            // when
            ValueTask<List<Address>> retrieveAddressesTask =
                this.mapboxAddressService.RetrieveAddressesAsync(
                    someAddressRequest,
                    TestContext.Current.CancellationToken);

            MapboxAddressDependencyValidationException actualMapboxAddressDependencyValidationException =
                await Assert.ThrowsAsync<MapboxAddressDependencyValidationException>(
                    retrieveAddressesTask.AsTask);

            // then
            actualMapboxAddressDependencyValidationException.Should().BeEquivalentTo(
                expectedMapboxAddressDependencyValidationException);

            this.mapboxBrokerMock.Verify(broker =>
                broker.GetAddressesAsync(
                    It.IsAny<MapboxSearch>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxAddressDependencyValidationException))),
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

            var failedMapboxAddressDependencyException =
                new FailedMapboxAddressDependencyException(
                    message: "Failed Mapbox address dependency error occurred, contact support.",
                    innerException: dependencyException,
                    data: dependencyException.Data);

            var expectedMapboxAddressDependencyException =
                new MapboxAddressDependencyException(
                    message: "Mapbox address dependency error occurred, contact support.",
                    innerException: failedMapboxAddressDependencyException);

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetAddressesAsync(
                    It.IsAny<MapboxSearch>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<Address>> retrieveAddressesTask =
                this.mapboxAddressService.RetrieveAddressesAsync(
                    someAddressRequest,
                    TestContext.Current.CancellationToken);

            MapboxAddressDependencyException actualMapboxAddressDependencyException =
                await Assert.ThrowsAsync<MapboxAddressDependencyException>(
                    retrieveAddressesTask.AsTask);

            // then
            actualMapboxAddressDependencyException.Should().BeEquivalentTo(
                expectedMapboxAddressDependencyException);

            this.mapboxBrokerMock.Verify(broker =>
                broker.GetAddressesAsync(
                    It.IsAny<MapboxSearch>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogCriticalAsync(It.Is(SameExceptionAs(
                    expectedMapboxAddressDependencyException))),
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

            var failedMapboxAddressDependencyException =
                new FailedMapboxAddressDependencyException(
                    message: "Failed Mapbox address dependency error occurred, contact support.",
                    innerException: dependencyException,
                    data: dependencyException.Data);

            var expectedMapboxAddressDependencyException =
                new MapboxAddressDependencyException(
                    message: "Mapbox address dependency error occurred, contact support.",
                    innerException: failedMapboxAddressDependencyException);

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetAddressesAsync(
                    It.IsAny<MapboxSearch>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<Address>> retrieveAddressesTask =
                this.mapboxAddressService.RetrieveAddressesAsync(
                    someAddressRequest,
                    TestContext.Current.CancellationToken);

            MapboxAddressDependencyException actualMapboxAddressDependencyException =
                await Assert.ThrowsAsync<MapboxAddressDependencyException>(
                    retrieveAddressesTask.AsTask);

            // then
            actualMapboxAddressDependencyException.Should().BeEquivalentTo(
                expectedMapboxAddressDependencyException);

            this.mapboxBrokerMock.Verify(broker =>
                broker.GetAddressesAsync(
                    It.IsAny<MapboxSearch>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxAddressDependencyException))),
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

            var timeoutMapboxAddressException =
                new TimeoutMapboxAddressException(
                    message: "Failed Mapbox address timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedMapboxAddressDependencyException =
                new MapboxAddressDependencyException(
                    message: "Mapbox address dependency error occurred, contact support.",
                    innerException: timeoutMapboxAddressException);

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetAddressesAsync(
                    It.IsAny<MapboxSearch>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<Address>> retrieveAddressesTask =
                this.mapboxAddressService.RetrieveAddressesAsync(
                    someAddressRequest,
                    TestContext.Current.CancellationToken);

            MapboxAddressDependencyException actualMapboxAddressDependencyException =
                await Assert.ThrowsAsync<MapboxAddressDependencyException>(
                    retrieveAddressesTask.AsTask);

            // then
            actualMapboxAddressDependencyException.Should().BeEquivalentTo(
                expectedMapboxAddressDependencyException);

            this.mapboxBrokerMock.Verify(broker =>
                broker.GetAddressesAsync(
                    It.IsAny<MapboxSearch>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxAddressDependencyException))),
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
                this.mapboxAddressService.RetrieveAddressesAsync(someAddressRequest, cancelledToken);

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

            var failedMapboxAddressServiceException =
                new FailedMapboxAddressServiceException(
                    message: "Failed Mapbox address service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedMapboxAddressServiceException =
                new MapboxAddressServiceException(
                    message: "Mapbox address service error occurred, contact support.",
                    innerException: failedMapboxAddressServiceException);

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetAddressesAsync(
                    It.IsAny<MapboxSearch>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<Address>> retrieveAddressesTask =
                this.mapboxAddressService.RetrieveAddressesAsync(
                    someAddressRequest,
                    TestContext.Current.CancellationToken);

            MapboxAddressServiceException actualMapboxAddressServiceException =
                await Assert.ThrowsAsync<MapboxAddressServiceException>(
                    retrieveAddressesTask.AsTask);

            // then
            actualMapboxAddressServiceException.Should().BeEquivalentTo(
                expectedMapboxAddressServiceException);

            this.mapboxBrokerMock.Verify(broker =>
                broker.GetAddressesAsync(
                    It.IsAny<MapboxSearch>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxAddressServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
