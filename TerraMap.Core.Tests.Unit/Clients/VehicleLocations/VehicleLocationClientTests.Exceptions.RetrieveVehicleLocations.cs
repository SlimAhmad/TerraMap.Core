// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.VehicleLocations;
using TerraMap.Core.Models.Clients.VehicleLocations.Exceptions;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Clients.VehicleLocations
{
    public partial class VehicleLocationClientTests
    {
        [Theory]
        [MemberData(nameof(ValidationExceptions))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfValidationErrorOccursAsync(
            Xeption validationException)
        {
            // given
            VehicleLocationRequest someVehicleLocationRequest = CreateRandomVehicleLocationRequest();
            var innerException = validationException.InnerException as Xeption;

            var expectedVehicleLocationClientValidationException =
                new VehicleLocationClientValidationException(
                    message: "Vehicle location client validation error occurred, fix the errors and try again.",
                    innerException: innerException,
                    data: innerException.Data);

            this.vehicleLocationServiceMock.Setup(service =>
                service.RetrieveVehicleLocationsAsync(someVehicleLocationRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(validationException);

            // when
            ValueTask<VehicleLocationUpdate> retrieveVehicleLocationsTask =
                this.vehicleLocationClient.RetrieveVehicleLocationsAsync(
                    someVehicleLocationRequest,
                    TestContext.Current.CancellationToken);

            VehicleLocationClientValidationException actualVehicleLocationClientValidationException =
                await Assert.ThrowsAsync<VehicleLocationClientValidationException>(
                    retrieveVehicleLocationsTask.AsTask);

            // then
            actualVehicleLocationClientValidationException.Should().BeEquivalentTo(
                expectedVehicleLocationClientValidationException);

            this.vehicleLocationServiceMock.Verify(service =>
                service.RetrieveVehicleLocationsAsync(someVehicleLocationRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.vehicleLocationServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfDependencyErrorOccursAsync(
            Xeption dependencyException)
        {
            // given
            VehicleLocationRequest someVehicleLocationRequest = CreateRandomVehicleLocationRequest();
            var innerException = dependencyException.InnerException as Xeption;

            var expectedVehicleLocationClientDependencyException =
                new VehicleLocationClientDependencyException(
                    message: "Vehicle location client dependency error occurred, contact support.",
                    innerException: innerException,
                    data: innerException.Data);

            this.vehicleLocationServiceMock.Setup(service =>
                service.RetrieveVehicleLocationsAsync(someVehicleLocationRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<VehicleLocationUpdate> retrieveVehicleLocationsTask =
                this.vehicleLocationClient.RetrieveVehicleLocationsAsync(
                    someVehicleLocationRequest,
                    TestContext.Current.CancellationToken);

            VehicleLocationClientDependencyException actualVehicleLocationClientDependencyException =
                await Assert.ThrowsAsync<VehicleLocationClientDependencyException>(
                    retrieveVehicleLocationsTask.AsTask);

            // then
            actualVehicleLocationClientDependencyException.Should().BeEquivalentTo(
                expectedVehicleLocationClientDependencyException);

            this.vehicleLocationServiceMock.Verify(service =>
                service.RetrieveVehicleLocationsAsync(someVehicleLocationRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.vehicleLocationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveIfServiceErrorOccursAsync()
        {
            // given
            VehicleLocationRequest someVehicleLocationRequest = CreateRandomVehicleLocationRequest();
            var serviceException = new Exception(GetRandomString());
            var innerException = new Xeption(serviceException.Message, serviceException);

            var expectedVehicleLocationClientServiceException =
                new VehicleLocationClientServiceException(
                    message: "Vehicle location client service error occurred, contact support.",
                    innerException: innerException,
                    data: serviceException.Data);

            this.vehicleLocationServiceMock.Setup(service =>
                service.RetrieveVehicleLocationsAsync(someVehicleLocationRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<VehicleLocationUpdate> retrieveVehicleLocationsTask =
                this.vehicleLocationClient.RetrieveVehicleLocationsAsync(
                    someVehicleLocationRequest,
                    TestContext.Current.CancellationToken);

            VehicleLocationClientServiceException actualVehicleLocationClientServiceException =
                await Assert.ThrowsAsync<VehicleLocationClientServiceException>(
                    retrieveVehicleLocationsTask.AsTask);

            // then
            actualVehicleLocationClientServiceException.Should().BeEquivalentTo(
                expectedVehicleLocationClientServiceException);

            this.vehicleLocationServiceMock.Verify(service =>
                service.RetrieveVehicleLocationsAsync(someVehicleLocationRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.vehicleLocationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawOnRetrieveAsync()
        {
            // given
            VehicleLocationRequest someVehicleLocationRequest = CreateRandomVehicleLocationRequest();
            var cancelledToken = new CancellationToken(canceled: true);
            var operationCanceledException = new OperationCanceledException(cancelledToken);

            this.vehicleLocationServiceMock.Setup(service =>
                service.RetrieveVehicleLocationsAsync(someVehicleLocationRequest, cancelledToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<VehicleLocationUpdate> retrieveVehicleLocationsTask =
                this.vehicleLocationClient.RetrieveVehicleLocationsAsync(someVehicleLocationRequest, cancelledToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    retrieveVehicleLocationsTask.AsTask);

            // then
            actualException.Should().BeSameAs(operationCanceledException);
        }
    }
}
