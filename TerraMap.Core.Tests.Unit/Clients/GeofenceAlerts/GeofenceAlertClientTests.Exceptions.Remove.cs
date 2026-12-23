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
using TerraMap.Core.Models.Clients.GeofenceAlerts.Exceptions;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Clients.GeofenceAlerts
{
    public partial class GeofenceAlertClientTests
    {
        [Theory]
        [MemberData(nameof(ValidationExceptions))]
        public async Task ShouldThrowValidationExceptionOnRemoveIfValidationErrorOccursAsync(
            Xeption validationException)
        {
            // given
            string someVehicleId = GetRandomString();
            var innerException = validationException.InnerException as Xeption;

            var expectedGeofenceAlertClientValidationException =
                new GeofenceAlertClientValidationException(
                    message: "Geofence alert client validation error occurred, fix the errors and try again.",
                    innerException: innerException,
                    data: innerException.Data);

            this.geofenceAlertProcessingServiceMock.Setup(service =>
                service.RemoveVehicleByIdAsync(someVehicleId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(validationException);

            // when
            ValueTask<List<string>> removeTask = this.geofenceAlertClient.RemoveVehicleByIdAsync(
                someVehicleId,
                TestContext.Current.CancellationToken);

            GeofenceAlertClientValidationException actualException =
                await Assert.ThrowsAsync<GeofenceAlertClientValidationException>(removeTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedGeofenceAlertClientValidationException);

            this.geofenceAlertProcessingServiceMock.Verify(service =>
                service.RemoveVehicleByIdAsync(someVehicleId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.geofenceAlertProcessingServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRemoveIfDependencyErrorOccursAsync(
            Xeption dependencyException)
        {
            // given
            string someVehicleId = GetRandomString();
            var innerException = dependencyException.InnerException as Xeption;

            var expectedGeofenceAlertClientDependencyException =
                new GeofenceAlertClientDependencyException(
                    message: "Geofence alert client dependency error occurred, contact support.",
                    innerException: innerException,
                    data: innerException.Data);

            this.geofenceAlertProcessingServiceMock.Setup(service =>
                service.RemoveVehicleByIdAsync(someVehicleId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<string>> removeTask = this.geofenceAlertClient.RemoveVehicleByIdAsync(
                someVehicleId,
                TestContext.Current.CancellationToken);

            GeofenceAlertClientDependencyException actualException =
                await Assert.ThrowsAsync<GeofenceAlertClientDependencyException>(removeTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedGeofenceAlertClientDependencyException);

            this.geofenceAlertProcessingServiceMock.Verify(service =>
                service.RemoveVehicleByIdAsync(someVehicleId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.geofenceAlertProcessingServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRemoveIfServiceErrorOccursAsync()
        {
            // given
            string someVehicleId = GetRandomString();
            var serviceException = new Exception(GetRandomString());
            var innerException = new Xeption(serviceException.Message, serviceException);

            var expectedGeofenceAlertClientServiceException =
                new GeofenceAlertClientServiceException(
                    message: "Geofence alert client service error occurred, contact support.",
                    innerException: innerException,
                    data: innerException.Data);

            this.geofenceAlertProcessingServiceMock.Setup(service =>
                service.RemoveVehicleByIdAsync(someVehicleId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<string>> removeTask = this.geofenceAlertClient.RemoveVehicleByIdAsync(
                someVehicleId,
                TestContext.Current.CancellationToken);

            GeofenceAlertClientServiceException actualException =
                await Assert.ThrowsAsync<GeofenceAlertClientServiceException>(removeTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedGeofenceAlertClientServiceException);

            this.geofenceAlertProcessingServiceMock.Verify(service =>
                service.RemoveVehicleByIdAsync(someVehicleId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.geofenceAlertProcessingServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawOnRemoveAsync()
        {
            // given
            string someVehicleId = GetRandomString();
            var cancelledToken = new CancellationToken(canceled: true);
            var operationCanceledException = new OperationCanceledException(cancelledToken);

            this.geofenceAlertProcessingServiceMock.Setup(service =>
                service.RemoveVehicleByIdAsync(someVehicleId, cancelledToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<string>> removeTask =
                this.geofenceAlertClient.RemoveVehicleByIdAsync(someVehicleId, cancelledToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(removeTask.AsTask);

            // then
            actualException.Should().BeSameAs(operationCanceledException);
        }
    }
}
