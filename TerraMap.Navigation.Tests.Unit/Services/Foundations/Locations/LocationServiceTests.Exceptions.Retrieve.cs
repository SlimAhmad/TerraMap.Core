// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Locations;
using TerraMap.Navigation.Models.Services.Foundations.Locations.Exceptions;

namespace TerraMap.Navigation.Tests.Unit.Services.Foundations.Locations
{
    public partial class LocationServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfProviderRejectsAndLogItAsync()
        {
            // given
            LocationRequest someLocationRequest = CreateRandomLocationRequest();
            var providerException = new FakeLocationProviderValidationException(GetRandomString());

            var rejectedLocationException =
                new RejectedLocationException(
                    message: "Location request was rejected by the provider, fix the errors and try again.",
                    innerException: providerException,
                    data: providerException.Data);

            var expectedLocationDependencyValidationException =
                new LocationDependencyValidationException(
                    message: "Location dependency validation error occurred, fix the errors and try again.",
                    innerException: rejectedLocationException);

            SetupCapabilities(CreateLocationCapabilities());

            this.locationBrokerMock.Setup(broker =>
                broker.GetLocationAsync(someLocationRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(providerException);

            // when
            ValueTask<Location> retrieveLocationTask =
                this.locationService.RetrieveLocationAsync(
                    someLocationRequest,
                    TestContext.Current.CancellationToken);

            LocationDependencyValidationException actualLocationDependencyValidationException =
                await Assert.ThrowsAsync<LocationDependencyValidationException>(
                    retrieveLocationTask.AsTask);

            // then
            actualLocationDependencyValidationException.Should().BeEquivalentTo(
                expectedLocationDependencyValidationException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedLocationDependencyValidationException))),
                        Times.Once);

            this.locationBrokerMock.Verify(broker =>
                broker.GetLocationAsync(someLocationRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(ProviderFailures))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfProviderFailsAndLogItAsync(
            Exception providerException)
        {
            // given
            LocationRequest someLocationRequest = CreateRandomLocationRequest();

            var failedLocationDependencyException =
                new FailedLocationDependencyException(
                    message: "Failed location dependency error occurred, contact support.",
                    innerException: providerException,
                    data: providerException.Data);

            var expectedLocationDependencyException =
                new LocationDependencyException(
                    message: "Location dependency error occurred, contact support.",
                    innerException: failedLocationDependencyException);

            SetupCapabilities(CreateLocationCapabilities());

            this.locationBrokerMock.Setup(broker =>
                broker.GetLocationAsync(someLocationRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(providerException);

            // when
            ValueTask<Location> retrieveLocationTask =
                this.locationService.RetrieveLocationAsync(
                    someLocationRequest,
                    TestContext.Current.CancellationToken);

            LocationDependencyException actualLocationDependencyException =
                await Assert.ThrowsAsync<LocationDependencyException>(
                    retrieveLocationTask.AsTask);

            // then
            actualLocationDependencyException.Should().BeEquivalentTo(
                expectedLocationDependencyException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedLocationDependencyException))),
                        Times.Once);

            this.locationBrokerMock.Verify(broker =>
                broker.GetLocationAsync(someLocationRequest, It.IsAny<CancellationToken>()),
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
            LocationRequest someLocationRequest = CreateRandomLocationRequest();

            // HttpClient reports its own timeout with an inner token that is already cancelled.
            var operationCanceledException =
                new OperationCanceledException(new CancellationToken(canceled: isInnerTokenCancelled));

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutLocationException =
                new TimeoutLocationException(
                    message: "Failed location timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedLocationDependencyException =
                new LocationDependencyException(
                    message: "Location dependency error occurred, contact support.",
                    innerException: timeoutLocationException);

            SetupCapabilities(CreateLocationCapabilities());

            this.locationBrokerMock.Setup(broker =>
                broker.GetLocationAsync(someLocationRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Location> retrieveLocationTask =
                this.locationService.RetrieveLocationAsync(
                    someLocationRequest,
                    TestContext.Current.CancellationToken);

            LocationDependencyException actualLocationDependencyException =
                await Assert.ThrowsAsync<LocationDependencyException>(
                    retrieveLocationTask.AsTask);

            // then
            actualLocationDependencyException.Should().BeEquivalentTo(
                expectedLocationDependencyException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedLocationDependencyException))),
                        Times.Once);

            this.locationBrokerMock.Verify(broker =>
                broker.GetLocationAsync(someLocationRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveAsync()
        {
            // given
            LocationRequest someLocationRequest = CreateRandomLocationRequest();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<Location> retrieveLocationTask =
                this.locationService.RetrieveLocationAsync(someLocationRequest, cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveLocationTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveIfServiceErrorOccursAndLogItAsync()
        {
            // given
            LocationRequest someLocationRequest = CreateRandomLocationRequest();
            var serviceException = new Exception(GetRandomString());

            var failedLocationServiceException =
                new FailedLocationServiceException(
                    message: "Failed location service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedLocationServiceException =
                new LocationServiceException(
                    message: "Location service error occurred, contact support.",
                    innerException: failedLocationServiceException);

            SetupCapabilities(CreateLocationCapabilities());

            this.locationBrokerMock.Setup(broker =>
                broker.GetLocationAsync(someLocationRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<Location> retrieveLocationTask =
                this.locationService.RetrieveLocationAsync(
                    someLocationRequest,
                    TestContext.Current.CancellationToken);

            LocationServiceException actualLocationServiceException =
                await Assert.ThrowsAsync<LocationServiceException>(
                    retrieveLocationTask.AsTask);

            // then
            actualLocationServiceException.Should().BeEquivalentTo(
                expectedLocationServiceException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedLocationServiceException))),
                        Times.Once);

            this.locationBrokerMock.Verify(broker =>
                broker.GetLocationAsync(someLocationRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
