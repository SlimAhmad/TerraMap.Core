// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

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
        public async Task ShouldThrowValidationExceptionOnRetrieveIfVehicleLocationRequestIsNullAndLogItAsync()
        {
            // given
            VehicleLocationRequest nullVehicleLocationRequest = null;

            var nullVehicleLocationRequestException =
                new NullVehicleLocationRequestException(
                    message: "Vehicle location request is null.");

            var expectedVehicleLocationValidationException =
                new VehicleLocationValidationException(
                    message: "Vehicle location validation error occurred, fix the errors and try again.",
                    innerException: nullVehicleLocationRequestException);

            // when
            ValueTask<VehicleLocationUpdate> retrieveVehicleLocationsTask =
                this.vehicleLocationService.RetrieveVehicleLocationsAsync(
                    nullVehicleLocationRequest,
                    TestContext.Current.CancellationToken);

            VehicleLocationValidationException actualVehicleLocationValidationException =
                await Assert.ThrowsAsync<VehicleLocationValidationException>(
                    retrieveVehicleLocationsTask.AsTask);

            // then
            actualVehicleLocationValidationException.Should().BeEquivalentTo(
                expectedVehicleLocationValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedVehicleLocationValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfVehicleLocationRequestIsInvalidAndLogItAsync()
        {
            // given
            var invalidVehicleLocationRequest = new VehicleLocationRequest();
            invalidVehicleLocationRequest.ChangedAfterVersion = -1;

            var invalidVehicleLocationRequestException =
                new InvalidVehicleLocationRequestException(
                    message: "Vehicle location request is invalid, fix the errors and try again.");

            invalidVehicleLocationRequestException.AddData(
                key: nameof(VehicleLocationRequest.ChangedAfterVersion),
                values: "Value can't be below 0");

            var expectedVehicleLocationValidationException =
                new VehicleLocationValidationException(
                    message: "Vehicle location validation error occurred, fix the errors and try again.",
                    innerException: invalidVehicleLocationRequestException);

            // when
            ValueTask<VehicleLocationUpdate> retrieveVehicleLocationsTask =
                this.vehicleLocationService.RetrieveVehicleLocationsAsync(
                    invalidVehicleLocationRequest,
                    TestContext.Current.CancellationToken);

            VehicleLocationValidationException actualVehicleLocationValidationException =
                await Assert.ThrowsAsync<VehicleLocationValidationException>(
                    retrieveVehicleLocationsTask.AsTask);

            // then
            actualVehicleLocationValidationException.Should().BeEquivalentTo(
                expectedVehicleLocationValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedVehicleLocationValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfNoProviderIsRegisteredAndLogItAsync()
        {
            // given
            VehicleLocationRequest someVehicleLocationRequest = CreateRandomVehicleLocationRequest();
            LocationCapabilities noLocationCapabilities = null;

            var notSupportedVehicleLocationException =
                new NotSupportedVehicleLocationException(
                    message: "Vehicle locations are not supported, no vehicle location provider is registered.");

            var expectedVehicleLocationValidationException =
                new VehicleLocationValidationException(
                    message: "Vehicle location validation error occurred, fix the errors and try again.",
                    innerException: notSupportedVehicleLocationException);

            SetupCapabilities(noLocationCapabilities);

            // when
            ValueTask<VehicleLocationUpdate> retrieveVehicleLocationsTask =
                this.vehicleLocationService.RetrieveVehicleLocationsAsync(
                    someVehicleLocationRequest,
                    TestContext.Current.CancellationToken);

            VehicleLocationValidationException actualVehicleLocationValidationException =
                await Assert.ThrowsAsync<VehicleLocationValidationException>(
                    retrieveVehicleLocationsTask.AsTask);

            // then
            actualVehicleLocationValidationException.Should().BeEquivalentTo(
                expectedVehicleLocationValidationException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedVehicleLocationValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfProviderReturnsNoUpdateAndLogItAsync()
        {
            // given
            VehicleLocationRequest someVehicleLocationRequest = CreateRandomVehicleLocationRequest();

            var notFoundVehicleLocationException =
                new NotFoundVehicleLocationException(
                    message: "Could not find the vehicle locations.");

            var expectedVehicleLocationValidationException =
                new VehicleLocationValidationException(
                    message: "Vehicle location validation error occurred, fix the errors and try again.",
                    innerException: notFoundVehicleLocationException);

            SetupCapabilities(CreateLocationCapabilities());

            this.vehicleLocationBrokerMock.Setup(broker =>
                broker.GetVehicleLocationsAsync(someVehicleLocationRequest, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(value: null);

            // when
            ValueTask<VehicleLocationUpdate> retrieveVehicleLocationsTask =
                this.vehicleLocationService.RetrieveVehicleLocationsAsync(
                    someVehicleLocationRequest,
                    TestContext.Current.CancellationToken);

            VehicleLocationValidationException actualVehicleLocationValidationException =
                await Assert.ThrowsAsync<VehicleLocationValidationException>(
                    retrieveVehicleLocationsTask.AsTask);

            // then
            actualVehicleLocationValidationException.Should().BeEquivalentTo(
                expectedVehicleLocationValidationException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedVehicleLocationValidationException))),
                        Times.Once);

            this.vehicleLocationBrokerMock.Verify(broker =>
                broker.GetVehicleLocationsAsync(someVehicleLocationRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
