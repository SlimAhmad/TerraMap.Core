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
using TerraMap.Abstractions.VehicleLocations;
using TerraMap.Core.Models.Services.Foundations.VehicleLocations.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.VehicleLocations
{
    public partial class VehicleLocationServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfProviderRejectsAndLogItAsync()
        {
            // given
            VehicleLocationRequest someVehicleLocationRequest = CreateRandomVehicleLocationRequest();
            var providerException = new FakeVehicleLocationProviderValidationException(GetRandomString());

            var rejectedVehicleLocationException =
                new RejectedVehicleLocationException(
                    message: "Vehicle location request was rejected by the provider, " +
                            "fix the errors and try again.",
                    innerException: providerException,
                    data: providerException.Data);

            var expectedVehicleLocationDependencyValidationException =
                new VehicleLocationDependencyValidationException(
                    message: "Vehicle location dependency validation error occurred, fix the errors and try again.",
                    innerException: rejectedVehicleLocationException);

            SetupCapabilities(CreateLocationCapabilities());

            this.vehicleLocationBrokerMock.Setup(broker =>
                broker.GetVehicleLocationsAsync(someVehicleLocationRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(providerException);

            // when
            ValueTask<VehicleLocationUpdate> retrieveVehicleLocationsTask =
                this.vehicleLocationService.RetrieveVehicleLocationsAsync(
                    someVehicleLocationRequest,
                    TestContext.Current.CancellationToken);

            VehicleLocationDependencyValidationException actualVehicleLocationDependencyValidationException =
                await Assert.ThrowsAsync<VehicleLocationDependencyValidationException>(
                    retrieveVehicleLocationsTask.AsTask);

            // then
            actualVehicleLocationDependencyValidationException.Should().BeEquivalentTo(
                expectedVehicleLocationDependencyValidationException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedVehicleLocationDependencyValidationException))),
                        Times.Once);

            this.vehicleLocationBrokerMock.Verify(broker =>
                broker.GetVehicleLocationsAsync(someVehicleLocationRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(ProviderFailures))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfProviderFailsAndLogItAsync(
            Exception providerException)
        {
            // given
            VehicleLocationRequest someVehicleLocationRequest = CreateRandomVehicleLocationRequest();

            var failedVehicleLocationDependencyException =
                new FailedVehicleLocationDependencyException(
                    message: "Failed vehicle location dependency error occurred, contact support.",
                    innerException: providerException,
                    data: providerException.Data);

            var expectedVehicleLocationDependencyException =
                new VehicleLocationDependencyException(
                    message: "Vehicle location dependency error occurred, contact support.",
                    innerException: failedVehicleLocationDependencyException);

            SetupCapabilities(CreateLocationCapabilities());

            this.vehicleLocationBrokerMock.Setup(broker =>
                broker.GetVehicleLocationsAsync(someVehicleLocationRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(providerException);

            // when
            ValueTask<VehicleLocationUpdate> retrieveVehicleLocationsTask =
                this.vehicleLocationService.RetrieveVehicleLocationsAsync(
                    someVehicleLocationRequest,
                    TestContext.Current.CancellationToken);

            VehicleLocationDependencyException actualVehicleLocationDependencyException =
                await Assert.ThrowsAsync<VehicleLocationDependencyException>(
                    retrieveVehicleLocationsTask.AsTask);

            // then
            actualVehicleLocationDependencyException.Should().BeEquivalentTo(
                expectedVehicleLocationDependencyException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedVehicleLocationDependencyException))),
                        Times.Once);

            this.vehicleLocationBrokerMock.Verify(broker =>
                broker.GetVehicleLocationsAsync(someVehicleLocationRequest, It.IsAny<CancellationToken>()),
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
            VehicleLocationRequest someVehicleLocationRequest = CreateRandomVehicleLocationRequest();

            // HttpClient reports its own timeout with an inner token that is already cancelled.
            var operationCanceledException =
                new OperationCanceledException(new CancellationToken(canceled: isInnerTokenCancelled));

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutVehicleLocationException =
                new TimeoutVehicleLocationException(
                    message: "Failed vehicle location timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedVehicleLocationDependencyException =
                new VehicleLocationDependencyException(
                    message: "Vehicle location dependency error occurred, contact support.",
                    innerException: timeoutVehicleLocationException);

            SetupCapabilities(CreateLocationCapabilities());

            this.vehicleLocationBrokerMock.Setup(broker =>
                broker.GetVehicleLocationsAsync(someVehicleLocationRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<VehicleLocationUpdate> retrieveVehicleLocationsTask =
                this.vehicleLocationService.RetrieveVehicleLocationsAsync(
                    someVehicleLocationRequest,
                    TestContext.Current.CancellationToken);

            VehicleLocationDependencyException actualVehicleLocationDependencyException =
                await Assert.ThrowsAsync<VehicleLocationDependencyException>(
                    retrieveVehicleLocationsTask.AsTask);

            // then
            actualVehicleLocationDependencyException.Should().BeEquivalentTo(
                expectedVehicleLocationDependencyException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedVehicleLocationDependencyException))),
                        Times.Once);

            this.vehicleLocationBrokerMock.Verify(broker =>
                broker.GetVehicleLocationsAsync(someVehicleLocationRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveAsync()
        {
            // given
            VehicleLocationRequest someVehicleLocationRequest = CreateRandomVehicleLocationRequest();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<VehicleLocationUpdate> retrieveVehicleLocationsTask =
                this.vehicleLocationService.RetrieveVehicleLocationsAsync(someVehicleLocationRequest, cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveVehicleLocationsTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveIfServiceErrorOccursAndLogItAsync()
        {
            // given
            VehicleLocationRequest someVehicleLocationRequest = CreateRandomVehicleLocationRequest();
            var serviceException = new Exception(GetRandomString());

            var failedVehicleLocationServiceException =
                new FailedVehicleLocationServiceException(
                    message: "Failed vehicle location service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedVehicleLocationServiceException =
                new VehicleLocationServiceException(
                    message: "Vehicle location service error occurred, contact support.",
                    innerException: failedVehicleLocationServiceException);

            SetupCapabilities(CreateLocationCapabilities());

            this.vehicleLocationBrokerMock.Setup(broker =>
                broker.GetVehicleLocationsAsync(someVehicleLocationRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<VehicleLocationUpdate> retrieveVehicleLocationsTask =
                this.vehicleLocationService.RetrieveVehicleLocationsAsync(
                    someVehicleLocationRequest,
                    TestContext.Current.CancellationToken);

            VehicleLocationServiceException actualVehicleLocationServiceException =
                await Assert.ThrowsAsync<VehicleLocationServiceException>(
                    retrieveVehicleLocationsTask.AsTask);

            // then
            actualVehicleLocationServiceException.Should().BeEquivalentTo(
                expectedVehicleLocationServiceException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedVehicleLocationServiceException))),
                        Times.Once);

            this.vehicleLocationBrokerMock.Verify(broker =>
                broker.GetVehicleLocationsAsync(someVehicleLocationRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
